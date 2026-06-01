using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Threading;
using BlueStacks.Common;
using Newtonsoft.Json;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000270 RID: 624
	internal class GlobalKeyBoardMouseHooks
	{
		// Token: 0x060016E7 RID: 5863 RVA: 0x00089038 File Offset: 0x00087238
		private static IntPtr SetHook(GlobalKeyBoardMouseHooks.LowLevelMouseProc proc)
		{
			IntPtr intPtr;
			using (Process currentProcess = Process.GetCurrentProcess())
			{
				using (ProcessModule mainModule = currentProcess.MainModule)
				{
					intPtr = NativeMethods.SetWindowsHookEx(14, proc, NativeMethods.GetModuleHandle(mainModule.ModuleName), 0U);
				}
			}
			return intPtr;
		}

		// Token: 0x060016E8 RID: 5864 RVA: 0x0008909C File Offset: 0x0008729C
		private static IntPtr SetHook(GlobalKeyBoardMouseHooks.LowLevelKeyboardProc proc)
		{
			IntPtr intPtr;
			using (Process currentProcess = Process.GetCurrentProcess())
			{
				using (ProcessModule mainModule = currentProcess.MainModule)
				{
					intPtr = NativeMethods.SetWindowsHookEx(13, proc, NativeMethods.GetModuleHandle(mainModule.ModuleName), 0U);
				}
			}
			return intPtr;
		}

		// Token: 0x060016E9 RID: 5865 RVA: 0x00089100 File Offset: 0x00087300
		internal static void SetMouseMoveHook()
		{
			try
			{
				if (GlobalKeyBoardMouseHooks.mMouseHookId == IntPtr.Zero)
				{
					GlobalKeyBoardMouseHooks.mMouseHookId = GlobalKeyBoardMouseHooks.SetHook(GlobalKeyBoardMouseHooks.mMouseProc);
				}
			}
			catch (Exception ex)
			{
				Logger.Warning("Exception setting global mouse hook" + ex.ToString());
			}
		}

		// Token: 0x060016EA RID: 5866 RVA: 0x00089158 File Offset: 0x00087358
		internal static void SetBossKeyHook()
		{
			try
			{
				GlobalKeyBoardMouseHooks.SetKey(RegistryManager.Instance.BossKey);
				if (GlobalKeyBoardMouseHooks.mKeyboardHookID == IntPtr.Zero)
				{
					GlobalKeyBoardMouseHooks.mKeyboardHookID = GlobalKeyBoardMouseHooks.SetHook(GlobalKeyBoardMouseHooks.mKeyboardProc);
				}
			}
			catch (Exception ex)
			{
				Logger.Warning("Exception setting global hook" + ex.ToString());
			}
		}

		// Token: 0x060016EB RID: 5867 RVA: 0x000891C0 File Offset: 0x000873C0
		internal static void SetKey(string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				Logger.Warning("Cannot set an empty key");
				return;
			}
			string[] array = key.Split(new char[] { '+', ' ' }, StringSplitOptions.RemoveEmptyEntries);
			string bossKey = array[array.Length - 1];
			GlobalKeyBoardMouseHooks.sKey = IMAPKeys.mDictKeys.First((KeyValuePair<Key, string> x) => x.Value == bossKey).Key.ToString();
			GlobalKeyBoardMouseHooks.sIsControlUsedInBossKey = (GlobalKeyBoardMouseHooks.sIsAltUsedInBossKey = (GlobalKeyBoardMouseHooks.sIsShiftUsedInBossKey = false));
			foreach (string text in array)
			{
				if (string.Equals(text, "Ctrl", StringComparison.InvariantCulture))
				{
					GlobalKeyBoardMouseHooks.sIsControlUsedInBossKey = true;
				}
				else if (string.Equals(text, "Alt", StringComparison.InvariantCulture))
				{
					GlobalKeyBoardMouseHooks.sIsAltUsedInBossKey = true;
				}
				else if (string.Equals(text, "Shift", StringComparison.InvariantCulture))
				{
					GlobalKeyBoardMouseHooks.sIsShiftUsedInBossKey = true;
				}
			}
		}

		// Token: 0x060016EC RID: 5868 RVA: 0x0000F7A4 File Offset: 0x0000D9A4
		internal static void UnsetKey()
		{
			GlobalKeyBoardMouseHooks.sKey = string.Empty;
			GlobalKeyBoardMouseHooks.sIsControlUsedInBossKey = false;
			GlobalKeyBoardMouseHooks.sIsAltUsedInBossKey = false;
			GlobalKeyBoardMouseHooks.sIsShiftUsedInBossKey = false;
		}

		// Token: 0x060016ED RID: 5869 RVA: 0x0000F7C2 File Offset: 0x0000D9C2
		internal static void UnHookGlobalHooks()
		{
			NativeMethods.UnhookWindowsHookEx(GlobalKeyBoardMouseHooks.mKeyboardHookID);
			GlobalKeyBoardMouseHooks.mKeyboardHookID = IntPtr.Zero;
			GlobalKeyBoardMouseHooks.UnhookGlobalMouseHooks();
		}

		// Token: 0x060016EE RID: 5870 RVA: 0x0000F7DE File Offset: 0x0000D9DE
		internal static void UnhookGlobalMouseHooks()
		{
			if (GlobalKeyBoardMouseHooks.mMouseHookId != IntPtr.Zero)
			{
				NativeMethods.UnhookWindowsHookEx(GlobalKeyBoardMouseHooks.mMouseHookId);
				GlobalKeyBoardMouseHooks.mMouseHookId = IntPtr.Zero;
			}
		}

		// Token: 0x060016EF RID: 5871 RVA: 0x000892B0 File Offset: 0x000874B0
		private static IntPtr KeyboardHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
		{
			try
			{
				if (GlobalKeyBoardMouseHooks.sIsEnableKeyboardHookLogging)
				{
					Logger.Info(string.Concat(new string[]
					{
						"Keyboard hook ..",
						nCode.ToString(),
						"..",
						wParam.ToString(),
						"..",
						lParam.ToString()
					}));
				}
				MainWindow window = BlueStacksUIUtils.ActivatedWindow;
				if (nCode >= 0 && (wParam == (IntPtr)256 || wParam == (IntPtr)260 || wParam == (IntPtr)257))
				{
					int num = Marshal.ReadInt32(lParam);
					Logger.Debug("Keyboard hook .." + num.ToString() + ".." + GlobalKeyBoardMouseHooks.sKey);
					if (wParam == (IntPtr)256 || wParam == (IntPtr)260)
					{
						if (!string.IsNullOrEmpty(GlobalKeyBoardMouseHooks.sKey) && num == (int)((Keys)Enum.Parse(typeof(Keys), GlobalKeyBoardMouseHooks.sKey, false)) && GlobalKeyBoardMouseHooks.sIsControlUsedInBossKey == (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl)) && GlobalKeyBoardMouseHooks.sIsAltUsedInBossKey == (Keyboard.IsKeyDown(Key.LeftAlt) || Keyboard.IsKeyDown(Key.RightAlt)) && GlobalKeyBoardMouseHooks.sIsShiftUsedInBossKey == (Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift)))
						{
							ThreadPool.QueueUserWorkItem(delegate(object obj)
							{
								if (BlueStacksUIUtils.DictWindows.Values.Count > 0)
								{
									MainWindow mainWindow = BlueStacksUIUtils.DictWindows.Values.ToList<MainWindow>()[0];
									mainWindow.Dispatcher.Invoke(new Action(delegate
									{
										try
										{
											if (!mainWindow.OwnedWindows.OfType<OnBoardingPopupWindow>().Any<OnBoardingPopupWindow>() && !mainWindow.OwnedWindows.OfType<GameOnboardingControl>().Any<GameOnboardingControl>())
											{
												GlobalKeyBoardMouseHooks.mIsHidden = !GlobalKeyBoardMouseHooks.mIsHidden;
												BlueStacksUIUtils.HideUnhideBlueStacks(GlobalKeyBoardMouseHooks.mIsHidden);
											}
										}
										catch
										{
										}
									}), new object[0]);
								}
							});
							return (IntPtr)1;
						}
						if (window != null && (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl)) && (Keyboard.IsKeyDown(Key.LeftAlt) || Keyboard.IsKeyDown(Key.RightAlt)))
						{
							if (num >= 96 && num <= 105)
							{
								num -= 48;
							}
							Key key = KeyInterop.KeyFromVirtualKey(num);
							string vkString = IMAPKeys.GetStringForFile(key);
							if (MainWindow.sMacroMapping.Keys.Contains(vkString))
							{
							ThreadPool.QueueUserWorkItem(delegate(object obj)
							{
								try
								{
									window.Dispatcher.Invoke(new Action(delegate
									{
										if (window.mSidebar.GetElementFromTag("sidebar_macro") != null && window.mSidebar.GetElementFromTag("sidebar_macro").Visibility == Visibility.Visible && window.mSidebar.GetElementFromTag("sidebar_macro").IsEnabled)
										{
											if (window.mIsMacroRecorderActive)
											{
												window.ShowToast(LocaleStrings.GetLocalizedString("STRING_STOP_RECORDING_FIRST", ""), "", "", false);
												return;
											}
											if (window.mIsMacroPlaying)
											{
												CustomMessageWindow customMessageWindow = new CustomMessageWindow();
												BlueStacksUIBinding.Bind(customMessageWindow.TitleTextBlock, "STRING_CANNOT_RUN_MACRO", "");
												BlueStacksUIBinding.Bind(customMessageWindow.BodyTextBlock, "STRING_STOP_MACRO_SCRIPT", "");
												customMessageWindow.AddButton(ButtonColors.Blue, "STRING_OK", null, null, false, null);
												customMessageWindow.Owner = window;
												customMessageWindow.ShowDialog();
												return;
											}
											try
											{
												string text = Path.Combine(RegistryStrings.MacroRecordingsFolderPath, MainWindow.sMacroMapping[vkString] + ".json");
												if (File.Exists(text))
												{
													MacroRecording macroRecording = JsonConvert.DeserializeObject<MacroRecording>(File.ReadAllText(text), Utils.GetSerializerSettings());
													macroRecording.Name = MainWindow.sMacroMapping[vkString];
													window.mCommonHandler.FullMacroScriptPlayHandler(macroRecording);
													ClientStats.SendMiscellaneousStatsAsync("MacroOperations", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, "macro_play", "shortcut_keys", macroRecording.RecordingType.ToString(), string.IsNullOrEmpty(macroRecording.MacroId) ? "local" : "community", null, null);
												}
												return;
											}
											catch (Exception ex)
											{
												Logger.Error("Exception in macro play with shortcut: " + ex.ToString());
												return;
											}
										}
										Logger.Info("Macro not enabled for the current package: " + window.StaticComponents.mSelectedTabButton.PackageName);
									}), new object[0]);
								}
								catch
								{
								}
							});
							}
						}
					}
				}
			}
			catch
			{
			}
			return NativeMethods.CallNextHookEx(GlobalKeyBoardMouseHooks.mKeyboardHookID, nCode, wParam, lParam);
		}

		// Token: 0x060016F0 RID: 5872 RVA: 0x0000F806 File Offset: 0x0000DA06
		private static IntPtr MouseHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
		{
			return NativeMethods.CallNextHookEx(GlobalKeyBoardMouseHooks.mMouseHookId, nCode, wParam, lParam);
		}

		// Token: 0x04000E20 RID: 3616
		private static bool mIsHidden = false;

		// Token: 0x04000E21 RID: 3617
		private const int WH_KEYBOARD_LL = 13;

		// Token: 0x04000E22 RID: 3618
		private const int WM_KEYDOWN = 256;

		// Token: 0x04000E23 RID: 3619
		private const int WM_KEYUP = 257;

		// Token: 0x04000E24 RID: 3620
		private const int WM_SYSKEYDOWN = 260;

		// Token: 0x04000E25 RID: 3621
		private static readonly GlobalKeyBoardMouseHooks.LowLevelKeyboardProc mKeyboardProc = new GlobalKeyBoardMouseHooks.LowLevelKeyboardProc(GlobalKeyBoardMouseHooks.KeyboardHookCallback);

		// Token: 0x04000E26 RID: 3622
		private static IntPtr mKeyboardHookID = IntPtr.Zero;

		// Token: 0x04000E27 RID: 3623
		private static string sKey = null;

		// Token: 0x04000E28 RID: 3624
		private static bool sIsControlUsedInBossKey = false;

		// Token: 0x04000E29 RID: 3625
		private static bool sIsAltUsedInBossKey = false;

		// Token: 0x04000E2A RID: 3626
		private static bool sIsShiftUsedInBossKey = false;

		// Token: 0x04000E2B RID: 3627
		internal static bool sIsEnableKeyboardHookLogging = false;

		// Token: 0x04000E2C RID: 3628
		private static GlobalKeyBoardMouseHooks.LowLevelMouseProc mMouseProc = new GlobalKeyBoardMouseHooks.LowLevelMouseProc(GlobalKeyBoardMouseHooks.MouseHookCallback);

		// Token: 0x04000E2D RID: 3629
		private static IntPtr mMouseHookId = IntPtr.Zero;

		// Token: 0x04000E2E RID: 3630
		private const int WH_MOUSE_LL = 14;

		// Token: 0x02000271 RID: 625
		// (Invoke) Token: 0x060016F4 RID: 5876
		internal delegate IntPtr LowLevelMouseProc(int nCode, IntPtr wParam, IntPtr lParam);

		// Token: 0x02000272 RID: 626
		// (Invoke) Token: 0x060016F8 RID: 5880
		internal delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

		// Token: 0x02000273 RID: 627
		private enum MouseMessages
		{
			// Token: 0x04000E30 RID: 3632
			WM_LBUTTONDOWN = 513,
			// Token: 0x04000E31 RID: 3633
			WM_LBUTTONUP,
			// Token: 0x04000E32 RID: 3634
			WM_MOUSEMOVE = 512,
			// Token: 0x04000E33 RID: 3635
			WM_MOUSEWHEEL = 522,
			// Token: 0x04000E34 RID: 3636
			WM_RBUTTONDOWN = 516,
			// Token: 0x04000E35 RID: 3637
			WM_RBUTTONUP
		}

		// Token: 0x02000274 RID: 628
		private struct MSLLHOOKSTRUCT
		{
			// Token: 0x04000E36 RID: 3638
			public POINT pt;

			// Token: 0x04000E37 RID: 3639
			public uint mouseData;

			// Token: 0x04000E38 RID: 3640
			public uint flags;

			// Token: 0x04000E39 RID: 3641
			public uint time;

			// Token: 0x04000E3A RID: 3642
			public IntPtr dwExtraInfo;
		}
	}
}


