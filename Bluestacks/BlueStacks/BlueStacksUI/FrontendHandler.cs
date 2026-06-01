using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using BlueStacks.Common;
using Newtonsoft.Json.Linq;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020001B9 RID: 441
	public class FrontendHandler
	{
		// Token: 0x14000014 RID: 20
		// (add) Token: 0x0600118A RID: 4490 RVA: 0x0006E2C0 File Offset: 0x0006C4C0
		// (remove) Token: 0x0600118B RID: 4491 RVA: 0x0006E2F8 File Offset: 0x0006C4F8
		internal event EventHandler mEventOnFrontendClosed;

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x0600118C RID: 4492 RVA: 0x0000C949 File Offset: 0x0000AB49
		// (set) Token: 0x0600118D RID: 4493 RVA: 0x0000C951 File Offset: 0x0000AB51
		internal bool IsRestartFrontendWhenClosed { get; set; }

		// Token: 0x0600118E RID: 4494 RVA: 0x0006E330 File Offset: 0x0006C530
		public FrontendHandler(string vmName)
		{
			this.mVmName = vmName;
			this.mWindowTitle = Oem.Instance.CommonAppTitleText + vmName;
			this.StartFrontend();
		}

		// Token: 0x0600118F RID: 4495 RVA: 0x0006E384 File Offset: 0x0006C584
		internal void FrontendHandler_ShowLowRAMMessage()
		{
			MainWindow parentWindow = this.ParentWindow;
			if (((parentWindow != null) ? new bool?(parentWindow.IsLoaded) : null).GetValueOrDefault())
			{
				CustomMessageWindow cmw = new CustomMessageWindow();
				cmw.TitleTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_PERF_WARNING", "");
				cmw.AddWarning(LocaleStrings.GetLocalizedString("STRING_LOW_AVAILABLE_RAM_TITLE", ""), "message_error");
				cmw.BodyTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_LOW_AVAILABLE_RAM_TEXT1", "") + Environment.NewLine + LocaleStrings.GetLocalizedString("STRING_LOW_AVAILABLE_RAM_TEXT2", "");
				cmw.AddButton(ButtonColors.Red, LocaleStrings.GetLocalizedString("STRING_CONTINUE_ANYWAY", ""), delegate(object o, EventArgs args)
				{
					cmw.Close();
				}, null, false, null);
				cmw.AddButton(ButtonColors.White, LocaleStrings.GetLocalizedString("STRING_CLOSE_BLUESTACKS", ""), delegate(object o, EventArgs args)
				{
					this.ParentWindow.Close();
				}, null, false, null);
				this.ParentWindow.ShowDimOverlay(null);
				cmw.Owner = this.ParentWindow.mDimOverlay;
				cmw.ShowDialog();
				this.ParentWindow.HideDimOverlay();
			}
		}

		// Token: 0x06001190 RID: 4496 RVA: 0x0000C95A File Offset: 0x0000AB5A
		internal void StartFrontend()
		{
			ThreadPool.QueueUserWorkItem(delegate(object obj)
			{
				Logger.Info("BOOT_STAGE: Starting player");
				if (ProcessUtils.IsLockInUse(Strings.GetPlayerLockName(this.mVmName, "bgp64")))
				{
					this.KillFrontend(true);
				}
				this.mEventOnFrontendClosed = null;
				this.mIsSufficientRAMAvailable = true;
				this.IsRestartFrontendWhenClosed = true;
				this.mFrontendStartTime = DateTime.Now;
				int num = BluestacksProcessHelper.StartFrontend(this.mVmName);
				if (this.ParentWindow == null)
				{
					this.WaitForParentWindowInit();
				}
				if (this.ParentWindow != null)
				{
					if (num == -5)
					{
						this.ParentWindow.Dispatcher.Invoke(new Action(delegate
						{
							Logger.Error("Hyper v enabled on this machine");
							CustomMessageWindow customMessageWindow = new CustomMessageWindow();
							BlueStacksUIBinding.Bind(customMessageWindow.TitleTextBlock, "STRING_RESTART_UTILITY_CANNOT_START", "");
							customMessageWindow.AddWarning(LocaleStrings.GetLocalizedString("STRING_HYPERV_ENABLED_WARNING", ""), "message_error");
							BlueStacksUIBinding.Bind(customMessageWindow.BodyTextBlock, "STRING_HYPERV_ENABLED_MESSAGE", "");
							customMessageWindow.AddButton(ButtonColors.Blue, "STRING_CHECK_FAQ", delegate(object sender1, EventArgs e1)
							{
								BlueStacksUIUtils.OpenUrl(WebHelper.GetUrlWithParams(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[]
								{
									WebHelper.GetServerHost(),
									"help_articles"
								})) + "&article=disable_hypervisor");
							}, null, false, null);
							customMessageWindow.ShowDialog();
							App.ExitApplication();
						}), new object[0]);
						return;
					}
					if (num == -2)
					{
						this.ParentWindow.Dispatcher.Invoke(new Action(delegate
						{
							Logger.Error("Android File Integrity check failed");
							CustomMessageWindow customMessageWindow2 = new CustomMessageWindow();
							BlueStacksUIBinding.Bind(customMessageWindow2.TitleTextBlock, "STRING_CORRUPT_INSTALLATION", "");
							BlueStacksUIBinding.Bind(customMessageWindow2.BodyTextBlock, "STRING_CORRUPT_INSTALLATION_MESSAGE", "");
							customMessageWindow2.AddButton(ButtonColors.Blue, "STRING_EXIT", null, null, false, null);
							customMessageWindow2.ShowDialog();
							App.ExitApplication();
						}), new object[0]);
						return;
					}
					if (num == -7)
					{
						this.ParentWindow.Dispatcher.Invoke(new Action(delegate
						{
							Logger.Error("VBox couldn't detect driver");
							CustomMessageWindow customMessageWindow3 = new CustomMessageWindow();
							BlueStacksUIBinding.Bind(customMessageWindow3.TitleTextBlock, "STRING_ENGINE_FAIL_HEADER", "");
							BlueStacksUIBinding.Bind(customMessageWindow3.BodyTextBlock, "STRING_COULDNT_BOOT_TRY_RESTART", "");
							customMessageWindow3.AddButton(ButtonColors.Blue, "STRING_RESTART_PC", new EventHandler(this.RestartPCEvent), null, false, null);
							customMessageWindow3.AddButton(ButtonColors.White, "STRING_EXIT", null, null, false, null);
							customMessageWindow3.ShowDialog();
							App.ExitApplication();
						}), new object[0]);
						return;
					}
					if (num == -6)
					{
						this.ParentWindow.Dispatcher.Invoke(new Action(delegate
						{
							Logger.Error("Unable to initialise audio on this machine");
							CustomMessageWindow customMessageWindow4 = new CustomMessageWindow();
							customMessageWindow4.ImageName = "sound_error";
							BlueStacksUIBinding.Bind(customMessageWindow4.TitleTextBlock, "STRING_AUDIO_SERVICE_FAILURE", "");
							BlueStacksUIBinding.Bind(customMessageWindow4.BodyTextBlockTitle, "STRING_AUDIO_SERVICE_FAILUE_FIX", "");
							customMessageWindow4.BodyTextBlockTitle.Visibility = Visibility.Visible;
							BlueStacksUIBinding.Bind(customMessageWindow4.BodyTextBlock, "STRING_AUDIO_SERVICE_FAILURE_ALTERNATE_FIX", "");
							customMessageWindow4.AddButton(ButtonColors.Blue, "STRING_READ_MORE", delegate(object sender1, EventArgs e1)
							{
								BlueStacksUIUtils.OpenUrl(WebHelper.GetUrlWithParams(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[]
								{
									WebHelper.GetServerHost(),
									"help_articles"
								})) + "&article=audio_service_issue");
							}, "external_link", true, null);
							customMessageWindow4.ShowDialog();
							App.ExitApplication();
						}), new object[0]);
						return;
					}
					if (num == -10)
					{
						this.ParentWindow.Dispatcher.Invoke(new Action(delegate
						{
							string url = null;
							url = WebHelper.GetUrlWithParams(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[]
							{
								WebHelper.GetServerHost(),
								"help_articles"
							}));
							url = string.Format(CultureInfo.InvariantCulture, "{0}&article={1}", new object[] { url, "enable_virtualization" });
							string text = "STRING_VTX_DISABLED_ENABLEIT_BODY";
							CustomMessageWindow customMessageWindow5 = new CustomMessageWindow();
							BlueStacksUIBinding.Bind(customMessageWindow5.TitleTextBlock, "STRING_RESTART_UTILITY_CANNOT_START", "");
							customMessageWindow5.AddAboveBodyWarning(LocaleStrings.GetLocalizedString("STRING_VTX_DISABLED_WARNING", ""));
							customMessageWindow5.AboveBodyWarningTextBlock.Visibility = Visibility.Visible;
							customMessageWindow5.MessageIcon.VerticalAlignment = VerticalAlignment.Center;
							BlueStacksUIBinding.Bind(customMessageWindow5.BodyTextBlock, text, "");
							customMessageWindow5.AddButton(ButtonColors.Blue, "STRING_CHECK_FAQ", delegate(object sender1, EventArgs e1)
							{
								BlueStacksUIUtils.OpenUrl(url);
							}, null, false, null);
							customMessageWindow5.AddButton(ButtonColors.White, "STRING_EXIT", null, null, false, null);
							customMessageWindow5.ShowDialog();
							App.ExitApplication();
						}), new object[0]);
						return;
					}
					if (this.IsRestartFrontendWhenClosed)
					{
						this.ParentWindow.Dispatcher.Invoke(new Action(delegate
						{
							if (this.frontendRestartAttempts < 2)
							{
								this.frontendRestartAttempts++;
								this.ParentWindow.RestartFrontend();
							}
						}), new object[0]);
						return;
					}
				}
				else
				{
					Logger.Error("parent window is null for vmName: {0} and frontend Exit code: {1}", new object[] { this.mVmName, num });
				}
			});
		}

		// Token: 0x06001191 RID: 4497 RVA: 0x0006E4D4 File Offset: 0x0006C6D4
		private void WaitForParentWindowInit()
		{
			Logger.Info("In method WaitForParentWindowInit for vmName: " + this.mVmName);
			int i = 20;
			while (i > 0)
			{
				i--;
				try
				{
					if (this.ParentWindow != null && BlueStacksUIUtils.DictWindows.ContainsKey(this.mVmName))
					{
						Logger.Info("parent window init for vmName: " + this.mVmName);
						return;
					}
					Thread.Sleep(200);
				}
				catch (Exception ex)
				{
					Logger.Error("Exception in wait for mainwindow init: " + ex.ToString());
					Thread.Sleep(200);
				}
			}
			Logger.Error("Parent window not init after {0} retries", new object[] { i });
		}

		// Token: 0x06001192 RID: 4498 RVA: 0x0000C96E File Offset: 0x0000AB6E
		private void RestartPCEvent(object sender, EventArgs e)
		{
			Process.Start("shutdown.exe", "/r /t 0");
		}

		// Token: 0x06001193 RID: 4499 RVA: 0x0000C980 File Offset: 0x0000AB80
		internal void KillFrontendAsync()
		{
			ThreadPool.QueueUserWorkItem(delegate(object obj)
			{
				this.KillFrontend(true);
			});
		}

		// Token: 0x06001194 RID: 4500 RVA: 0x0006E58C File Offset: 0x0006C78C
		internal void KillFrontend(bool isWaitForPlayerClosing = false)
		{
			try
			{
				this.IsRestartFrontendWhenClosed = false;
				Utils.StopFrontend(this.mVmName, isWaitForPlayerClosing);
			}
			catch (Exception ex)
			{
				Logger.Warning("Exception in killing frontend: " + ex.ToString());
			}
			finally
			{
				EventHandler eventHandler = this.mEventOnFrontendClosed;
				if (eventHandler != null)
				{
					eventHandler(this.mVmName, null);
				}
			}
		}

		// Token: 0x06001195 RID: 4501 RVA: 0x0006E5FC File Offset: 0x0006C7FC
		internal void EnableKeyMapping(bool isEnabled)
		{
			try
			{
				this.SendFrontendRequestAsync("setKeymappingState", new Dictionary<string, string> { 
				{
					"keymapping",
					isEnabled.ToString(CultureInfo.InvariantCulture)
				} });
			}
			catch (Exception ex)
			{
				Logger.Error("Failed to send EnableKeyMapping to frontend... Err : " + ex.ToString());
			}
		}

		// Token: 0x06001196 RID: 4502 RVA: 0x0006E65C File Offset: 0x0006C85C
		internal void GetScreenShot(string filePath)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>
			{
				{ "path", filePath },
				{
					"showSavedInfo",
					true.ToString(CultureInfo.InvariantCulture)
				}
			};
			this.SendFrontendRequestAsync("getScreenshot", dictionary);
		}

		// Token: 0x06001197 RID: 4503 RVA: 0x0006E6A0 File Offset: 0x0006C8A0
		internal void FrontendVisibleChanged(bool value)
		{
			try
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string> { 
				{
					"new_value",
					Convert.ToString(value, CultureInfo.InvariantCulture)
				} };
				if (RegistryManager.Instance.AreAllInstancesMuted || this.ParentWindow.EngineInstanceRegistry.IsMuted)
				{
					dictionary.Add("is_mute", Convert.ToString(true, CultureInfo.InvariantCulture));
				}
				else
				{
					dictionary.Add("is_mute", Convert.ToString(false, CultureInfo.InvariantCulture));
				}
				this.SendFrontendRequestAsync("frontendVisibleChanged", dictionary);
			}
			catch (Exception ex)
			{
				Logger.Error("Failed to send refresh keymap to frontend... Err : " + ex.ToString());
			}
		}

		// Token: 0x06001198 RID: 4504 RVA: 0x0006E74C File Offset: 0x0006C94C
		internal void RefreshKeyMap(string packageName)
		{
			try
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string> { { "package", packageName } };
				this.SendFrontendRequestAsync("refreshKeymap", dictionary);
			}
			catch (Exception ex)
			{
				Logger.Error("Failed to send refresh keymap to frontend... Err : " + ex.ToString());
			}
		}

		// Token: 0x06001199 RID: 4505 RVA: 0x0006E7A4 File Offset: 0x0006C9A4
		internal void DeactivateFrontend()
		{
			try
			{
				if (this.mFrontendHandle != IntPtr.Zero)
				{
					Logger.Debug("KMP deactivateFrontend");
					this.SendFrontendRequestAsync("deactivateFrontend", null);
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Failed to send deactivate to frontend.. Err : " + ex.ToString());
			}
		}

		// Token: 0x0600119A RID: 4506 RVA: 0x0006E804 File Offset: 0x0006CA04
		internal void ToggleStreamingMode(bool state)
		{
			this.ParentWindow.mTopBar.mSettingsMenuPopup.IsOpen = false;
			this.ParentWindow.Dispatcher.Invoke(new Action(delegate
			{
				Logger.Info("Streaming mode toggle called with state.." + state.ToString());
				this.ParentWindow.mStreamingModeEnabled = state;
				string text = this.ParentWindow.Handle.ToString();
				if (state)
				{
					text = "0";
				}
				Rectangle windowRectangle = this.GetWindowRectangle();
				if (windowRectangle.Width == 0 && windowRectangle.Height == 0)
				{
					windowRectangle.Width = (int)this.ParentWindow.Width;
					windowRectangle.Height = (int)this.ParentWindow.Height;
				}
				Dictionary<string, string> dict = new Dictionary<string, string>
				{
					{ "ParentHandle", text },
					{
						"X",
						windowRectangle.X.ToString(CultureInfo.InvariantCulture)
					},
					{
						"Y",
						windowRectangle.Y.ToString(CultureInfo.InvariantCulture)
					},
					{
						"Width",
						windowRectangle.Width.ToString(CultureInfo.InvariantCulture)
					},
					{
						"Height",
						windowRectangle.Height.ToString(CultureInfo.InvariantCulture)
					}
				};
				ThreadPool.QueueUserWorkItem(delegate(object obj1)
				{
					try
					{
						JObject jobject = JObject.Parse(JArray.Parse(this.SendFrontendRequest("setparent", dict))[0].ToString());
						if (jobject["success"].ToObject<bool>())
						{
							this.mFrontendHandle = new IntPtr(jobject["frontendhandle"].ToObject<int>());
							this.ParentWindow.Dispatcher.Invoke(new Action(delegate
							{
								this.ShowGLWindow();
							}), new object[0]);
						}
					}
					catch (Exception ex)
					{
						Logger.Error("Failed to send Show event to engine... err : " + ex.ToString());
					}
				});
			}), new object[0]);
		}

		// Token: 0x0600119B RID: 4507 RVA: 0x0006E860 File Offset: 0x0006CA60
		internal void ShowGLWindow()
		{
			if (this.CanfrontendBeResizedAndFocused())
			{
				this.ResizeWindow();
				return;
			}
			if (this.ParentWindow.mFrontendGrid.IsVisible)
			{
				if (!this.ParentWindow.Handle.ToString().Equals("0", StringComparison.OrdinalIgnoreCase))
				{
					this.sIsfrontendAlreadyVisible = true;
					if (this.mFrontendHandle == IntPtr.Zero)
					{
						ThreadPool.QueueUserWorkItem(delegate(object obj)
						{
							try
							{
								this.ParentWindow.Dispatcher.Invoke(new Action(delegate
								{
									Rectangle windowRectangle = this.GetWindowRectangle();
									Dictionary<string, string> dict = new Dictionary<string, string>
									{
										{
											"ParentHandle",
											(!this.ParentWindow.mStreamingModeEnabled) ? this.ParentWindow.Handle.ToString() : "0"
										},
										{
											"X",
											windowRectangle.X.ToString(CultureInfo.InvariantCulture)
										},
										{
											"Y",
											windowRectangle.Y.ToString(CultureInfo.InvariantCulture)
										},
										{
											"Width",
											windowRectangle.Width.ToString(CultureInfo.InvariantCulture)
										},
										{
											"Height",
											windowRectangle.Height.ToString(CultureInfo.InvariantCulture)
										}
									};
									if (windowRectangle.Width == 0 || windowRectangle.Height == 0)
									{
										this.sIsfrontendAlreadyVisible = false;
										return;
									}
									ThreadPool.QueueUserWorkItem(delegate(object obj1)
									{
										try
										{
											object obj2 = this.mLockObject;
											lock (obj2)
											{
												if (this.mFrontendHandle == IntPtr.Zero)
												{
													JObject jobject = JObject.Parse(JArray.Parse(this.SendFrontendRequest("setParent", dict))[0].ToString());
													if (jobject["success"].ToObject<bool>())
													{
														this.mFrontendHandle = new IntPtr(jobject["frontendhandle"].ToObject<int>());
													}
													Action<MainWindow> reparentingCompletedAction = this.ReparentingCompletedAction;
													if (reparentingCompletedAction != null)
													{
														reparentingCompletedAction(this.ParentWindow);
													}
													Logger.Debug("Set parent call completed. handle: " + this.mFrontendHandle.ToString());
												}
											}
										}
										catch (Exception ex2)
										{
											Logger.Error("Failed to send Show event to engine... err : " + ex2.ToString());
										}
									});
								}), new object[0]);
							}
							catch (Exception ex)
							{
								Logger.Error("Failed to send Show event to engine... err : " + ex.ToString());
							}
						});
						return;
					}
					this.ResizeWindow();
					return;
				}
			}
			else
			{
				this.sIsfrontendAlreadyVisible = false;
				if (this.mFrontendHandle != IntPtr.Zero)
				{
					InteropWindow.ShowWindow(this.mFrontendHandle, 0);
					if (KMManager.dictOverlayWindow.ContainsKey(this.ParentWindow) && this.ParentWindow.WindowState != WindowState.Maximized)
					{
						KMManager.ShowOverlayWindow(this.ParentWindow, false, false);
					}
				}
			}
		}

		// Token: 0x0600119C RID: 4508 RVA: 0x0000C994 File Offset: 0x0000AB94
		private bool CanfrontendBeResizedAndFocused()
		{
			return (this.ParentWindow.mDimOverlay == null || !this.ParentWindow.mDimOverlay.IsWindowVisible) && this.ParentWindow.mFrontendGrid.IsVisible && this.sIsfrontendAlreadyVisible;
		}

		// Token: 0x0600119D RID: 4509 RVA: 0x0006E934 File Offset: 0x0006CB34
		internal void ResizeWindow()
		{
			Rectangle windowRectangle = this.GetWindowRectangle();
			if (this.ParentWindow.mStreamingModeEnabled)
			{
				InteropWindow.ShowWindow(this.mFrontendHandle, 5);
			}
			else
			{
				InteropWindow.SetWindowPos(this.mFrontendHandle, (IntPtr)0, windowRectangle.X, windowRectangle.Y, windowRectangle.Width, windowRectangle.Height, 16448U);
			}
			if (KMManager.dictOverlayWindow.ContainsKey(this.ParentWindow))
			{
				if (this.ParentWindow.StaticComponents.mLastMappableWindowHandle == IntPtr.Zero)
				{
					this.ParentWindow.StaticComponents.mLastMappableWindowHandle = this.mFrontendHandle;
				}
				KMManager.dictOverlayWindow[this.ParentWindow].UpdateSize();
			}
			this.FocusFrontend();
			RegistryManager.Instance.FrontendHeight = windowRectangle.Height;
			RegistryManager.Instance.FrontendWidth = windowRectangle.Width;
		}

		// Token: 0x0600119E RID: 4510 RVA: 0x0006EA18 File Offset: 0x0006CC18
		internal Rectangle GetWindowRectangle()
		{
			Grid mFrontendGrid = this.ParentWindow.mFrontendGrid;
			global::System.Windows.Point point = mFrontendGrid.TranslatePoint(new global::System.Windows.Point(0.0, 0.0), this.ParentWindow);
			global::System.Drawing.Point point2 = new global::System.Drawing.Point((int)(MainWindow.sScalingFactor * point.X), (int)(MainWindow.sScalingFactor * point.Y));
			global::System.Drawing.Size size = new global::System.Drawing.Size((int)(mFrontendGrid.ActualWidth * MainWindow.sScalingFactor), (int)(mFrontendGrid.ActualHeight * MainWindow.sScalingFactor));
			return new Rectangle(point2, size);
		}

		// Token: 0x0600119F RID: 4511 RVA: 0x0006EAA0 File Offset: 0x0006CCA0
		internal void ChangeFrontendToPortraitMode()
		{
			Rectangle windowRectangle = this.GetWindowRectangle();
			InteropWindow.SetWindowPos(this.mFrontendHandle, (IntPtr)0, windowRectangle.X, windowRectangle.Y, windowRectangle.Width, windowRectangle.Height, 16448U);
		}

		// Token: 0x060011A0 RID: 4512 RVA: 0x0006EAE8 File Offset: 0x0006CCE8
		internal void FocusFrontend()
		{
			if (this.CanfrontendBeResizedAndFocused() && !this.ParentWindow.mStreamingModeEnabled && !this.ParentWindow.mIsFocusComeFromImap && this.ParentWindow.IsActive)
			{
				InteropWindow.SetFocus(this.mFrontendHandle);
				Logger.Debug("KMP REFRESH Frontend...." + Environment.StackTrace);
				this.SendFrontendRequestAsync("refreshWindow", null);
				return;
			}
			Logger.Debug("KMP CanfrontendBeResizedAndFocused false " + this.ParentWindow.mFrontendGrid.IsVisible.ToString() + this.sIsfrontendAlreadyVisible.ToString());
		}

		// Token: 0x060011A1 RID: 4513 RVA: 0x0000C9D1 File Offset: 0x0000ABD1
		internal void SendFrontendRequestAsync(string path, Dictionary<string, string> data = null)
		{
			ThreadPool.QueueUserWorkItem(delegate(object obj)
			{
				this.SendFrontendRequest(path, data);
			});
		}

		// Token: 0x060011A2 RID: 4514 RVA: 0x0006EB84 File Offset: 0x0006CD84
		internal string SendFrontendRequest(string path, Dictionary<string, string> data = null)
		{
			string text = string.Empty;
			try
			{
				text = HTTPUtils.SendRequestToEngine(path, data, this.ParentWindow.mVmName, 0, null, false, 1, 0, "");
			}
			catch (Exception ex)
			{
				Logger.Error("Exception in SendFrontendRequest: " + ex.ToString());
			}
			return text;
		}

		// Token: 0x060011A3 RID: 4515 RVA: 0x0006EBE0 File Offset: 0x0006CDE0
		internal static void UpdateBootTimeInregistry(DateTime time)
		{
			try
			{
				int num = (int)(DateTime.Now - time).TotalSeconds * 1000;
				int noOfBootCompleted = RegistryManager.Instance.NoOfBootCompleted;
				RegistryManager.Instance.LastBootTime = num;
				RegistryManager.Instance.NoOfBootCompleted = noOfBootCompleted + 1;
			}
			catch (Exception ex)
			{
				Logger.Error("Exception in UpdateBootTimeInregistry: " + ex.ToString());
			}
		}

		// Token: 0x060011A4 RID: 4516 RVA: 0x0006EC58 File Offset: 0x0006CE58
		internal void UpdateOverlaySizeStatus()
		{
			this.SendFrontendRequestAsync("sendGlWindowSize", new Dictionary<string, string> { 
			{
				"updateSize",
				(this.ParentWindow.WindowState == WindowState.Maximized).ToString(CultureInfo.InvariantCulture)
			} });
		}

		// Token: 0x04000B87 RID: 2951
		private int frontendRestartAttempts;

		// Token: 0x04000B88 RID: 2952
		internal MainWindow ParentWindow;

		// Token: 0x04000B89 RID: 2953
		private string mVmName;

		// Token: 0x04000B8A RID: 2954
		internal string mWindowTitle;

		// Token: 0x04000B8B RID: 2955
		private bool sIsfrontendAlreadyVisible;

		// Token: 0x04000B8C RID: 2956
		internal IntPtr mFrontendHandle;

		// Token: 0x04000B8D RID: 2957
		internal DateTime mFrontendStartTime = DateTime.Now;

		// Token: 0x04000B8F RID: 2959
		internal bool mIsSufficientRAMAvailable = true;

		// Token: 0x04000B90 RID: 2960
		internal bool IsShootingModeActivated;

		// Token: 0x04000B91 RID: 2961
		private object mLockObject = new object();

		// Token: 0x04000B92 RID: 2962
		internal Action<MainWindow> ReparentingCompletedAction;
	}
}
