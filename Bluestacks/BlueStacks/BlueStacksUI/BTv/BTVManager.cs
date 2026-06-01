using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Threading;
using BlueStacks.Common;
using Newtonsoft.Json.Linq;

namespace BlueStacks.BlueStacksUI.BTv
{
	// Token: 0x020002B6 RID: 694
	internal sealed class BTVManager : IDisposable
	{
		// Token: 0x0600199B RID: 6555 RVA: 0x000114E5 File Offset: 0x0000F6E5
		private BTVManager()
		{
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x0600199C RID: 6556 RVA: 0x00098EBC File Offset: 0x000970BC
		public static BTVManager Instance
		{
			get
			{
				if (BTVManager.instance == null)
				{
					object obj = BTVManager.syncRoot;
					lock (obj)
					{
						if (BTVManager.instance == null)
						{
							BTVManager.instance = new BTVManager();
						}
					}
				}
				return BTVManager.instance;
			}
		}

		// Token: 0x1700038F RID: 911
		// (set) Token: 0x0600199D RID: 6557 RVA: 0x000114F8 File Offset: 0x0000F6F8
		public static bool sWritingToFile
		{
			set
			{
				HTTPServer.FileWriteComplete = !value;
			}
		}

		// Token: 0x0600199E RID: 6558 RVA: 0x00098F14 File Offset: 0x00097114
		public void StartBlueStacksTV()
		{
			using (Process process = new Process())
			{
				string installDir = RegistryStrings.InstallDir;
				process.StartInfo.FileName = Path.Combine(installDir, "BlueStacksTV.exe");
				process.StartInfo.Arguments = "-u";
				process.Start();
				Thread.Sleep(1000);
				new Thread(new ThreadStart(this.StartPingBTVThread))
				{
					IsBackground = true
				}.Start();
			}
		}

		// Token: 0x0600199F RID: 6559 RVA: 0x000047D2 File Offset: 0x000029D2
		private void BtvWindow_Closing(object sender, CancelEventArgs e)
		{
		}

		// Token: 0x060019A0 RID: 6560 RVA: 0x00098FA0 File Offset: 0x000971A0
		internal static void BringToFront(CustomWindow win)
		{
			try
			{
				win.Dispatcher.Invoke(new Action(delegate
				{
					if (win.WindowState == WindowState.Minimized)
					{
						win.WindowState = WindowState.Normal;
					}
					win.Visibility = Visibility.Visible;
					win.Show();
					win.BringIntoView();
					if (!win.Topmost)
					{
						win.Topmost = true;
						win.Topmost = false;
					}
				}), new object[0]);
			}
			catch (Exception ex)
			{
				Logger.Error("An error was triggered in bringing BTv downloader to front", new object[] { ex.Message });
			}
		}

		// Token: 0x060019A1 RID: 6561 RVA: 0x0009900C File Offset: 0x0009720C
		public static void ReportObsErrorHandler(HttpListenerRequest req, HttpListenerResponse res)
		{
			Logger.Info("Got ReportObsErrorHandler");
			HTTPUtils.ParseRequest(req);
			try
			{
				StreamManager.Instance.ReportObsError("obs_error");
				StreamManager.Instance = null;
			}
			catch (Exception ex)
			{
				Logger.Error("Exception in ReportObsHandler");
				Logger.Error(ex.ToString());
			}
		}

		// Token: 0x060019A2 RID: 6562 RVA: 0x00011503 File Offset: 0x0000F703
		private void CancelBTvDownload(object sender, EventArgs e)
		{
			Logger.Info("User cancelled BTV download");
			this.sDownloading = false;
			if (this.sDownloader != null)
			{
				this.sDownloader.AbortDownload();
				if (BTVManager.IsBTVInstalled())
				{
					Directory.Delete(RegistryStrings.ObsDir, true);
				}
			}
		}

		// Token: 0x060019A3 RID: 6563 RVA: 0x00099068 File Offset: 0x00097268
		private void CancelDownloadConfirmation(object sender, EventArgs e)
		{
			MainWindow mainWindow = null;
			if (BlueStacksUIUtils.DictWindows.Count > 0)
			{
				mainWindow = BlueStacksUIUtils.DictWindows.Values.First<MainWindow>();
			}
			CustomMessageWindow customMessageWindow = new CustomMessageWindow();
			BlueStacksUIBinding.Bind(customMessageWindow.TitleTextBlock, "STRING_DOWNLOAD_IN_PROGRESS", "");
			BlueStacksUIBinding.Bind(customMessageWindow.BodyTextBlock, "STRING_BTV_DOWNLOAD_CANCEL", "");
			customMessageWindow.AddButton(ButtonColors.Red, "STRING_CANCEL", new EventHandler(this.CancelBTvDownload), null, false, null);
			customMessageWindow.AddButton(ButtonColors.White, "STRING_CONTINUE", null, null, false, null);
			customMessageWindow.Owner = mainWindow;
			customMessageWindow.ShowDialog();
		}

		// Token: 0x060019A4 RID: 6564 RVA: 0x0001153B File Offset: 0x0000F73B
		internal static bool IsBTVInstalled()
		{
			return Directory.Exists(RegistryStrings.BtvDir) && Directory.Exists(RegistryStrings.ObsDir);
		}

		// Token: 0x060019A5 RID: 6565 RVA: 0x000990FC File Offset: 0x000972FC
		internal static bool IsDirectXComponentsInstalled()
		{
			string systemDirectory = Environment.SystemDirectory;
			foreach (string text in new string[] { "D3DX10_43.DLL", "D3D10_1.DLL", "DXGI.DLL", "D3DCompiler_43.dll" })
			{
				if (!File.Exists(Path.Combine(systemDirectory, text)))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060019A6 RID: 6566 RVA: 0x0009915C File Offset: 0x0009735C
		public void MaybeDownloadAndLaunchBTv(MainWindow parentWindow)
		{
			if (BTVManager.IsBTVInstalled())
			{
				this.StartBlueStacksTV();
				return;
			}
			if (this.sDownloading && this.sWindow != null)
			{
				BTVManager.BringToFront(this.sWindow);
				return;
			}
			ExtensionPopupControl btvExtPopup = new ExtensionPopupControl();
			btvExtPopup.LoadExtensionPopupFromFolder("BTVExtensionPopup");
			btvExtPopup.DownloadClicked += (o, e) =>
			{
				BlueStacksUIUtils.CloseContainerWindow(btvExtPopup);
				this.sDownloading = true;
				this.sWindow = new CustomMessageWindow();
				BlueStacksUIBinding.Bind(this.sWindow.TitleTextBlock, "STRING_BTV_DOWNLOAD", "");
				BlueStacksUIBinding.Bind(this.sWindow.BodyTextBlock, "STRING_BTV_INSTALL_WAIT", "");
				BlueStacksUIBinding.Bind(this.sWindow.BodyWarningTextBlock, "STRING_BTV_WARNING", "");
				this.sWindow.AddButton(ButtonColors.Blue, "STRING_CANCEL", new EventHandler(this.CancelDownloadConfirmation), null, false, null);
				this.sWindow.BodyWarningTextBlock.Visibility = Visibility.Visible;
				this.sWindow.ProgressBarEnabled = true;
				this.sWindow.IsWindowMinizable = true;
				this.sWindow.IsWindowClosable = false;
				this.sWindow.ImageName = "BTVTopBar";
				this.sWindow.ShowInTaskbar = true;
				this.sWindow.Owner = parentWindow;
				this.sWindow.IsShowGLWindow = true;
				this.sWindow.Show();

				new Thread(() =>
				{
					if (!string.IsNullOrEmpty(RegistryManager.Instance.BtvDevServer))
					{
						BTVManager.sBTvUrl = RegistryManager.Instance.BtvDevServer;
					}
					string redirectedUrl = BTVManager.GetRedirectedUrl(BTVManager.sBTvUrl);
					if (redirectedUrl == null)
					{
						Logger.Error("The download url was null");
						return;
					}
					string fileName = Path.GetFileName(new Uri(redirectedUrl).LocalPath);
					string downloadPath = Path.Combine(Path.GetTempPath(), fileName);
					this.sDownloader = new LegacyDownloader(3, redirectedUrl, downloadPath);
					this.sDownloader.Download(percent =>
					{
						this.sWindow.Dispatcher.Invoke(new Action(() =>
						{
							this.sWindow.CustomProgressBar.Value = (double)percent;
						}), new object[0]);
					}, filePath =>
					{
						this.sWindow.Dispatcher.Invoke(new Action(() =>
						{
							this.sWindow.CustomProgressBar.Value = 100.0;
							this.sWindow.Close();
						}), new object[0]);
						Logger.Info("Successfully downloaded BlueStacks TV");
						this.sDownloading = false;
						BTVManager.ExtractBTv(downloadPath);
						parentWindow.Dispatcher.Invoke(new Action(() =>
						{
							parentWindow.mTopBar.mBtvButton.ImageName = "btv";
						}), new object[0]);
					}, ex =>
					{
						Logger.Error("Failed to download file: {0}. err: {1}", new object[] { downloadPath, ex.Message });
					}, null, null, null);
				})
				{
					IsBackground = true
				}.Start();
			};
			btvExtPopup.Height = parentWindow.ActualHeight * 0.8;
			btvExtPopup.Width = btvExtPopup.Height * 16.0 / 9.0;
			new ContainerWindow(parentWindow, btvExtPopup, (double)((int)btvExtPopup.Width), (double)((int)btvExtPopup.Height), false, true, false, -1.0, null);
		}

		// Token: 0x060019A7 RID: 6567 RVA: 0x00099278 File Offset: 0x00097478
		internal static void ReportOpenGLCaptureError(HttpListenerRequest req, HttpListenerResponse res)
		{
			Logger.Info("Got open gl CaptureError");
			try
			{
				StreamManager.Instance.ReportObsError("opengl_capture_error");
			}
			catch (Exception ex)
			{
				Logger.Error("Exception in ReportObsHandler");
				Logger.Error(ex.ToString());
			}
		}

		// Token: 0x060019A8 RID: 6568 RVA: 0x000992C8 File Offset: 0x000974C8
		internal static void ReportCaptureError(HttpListenerRequest req, HttpListenerResponse res)
		{
			Logger.Info("Got ReportCaptureError");
			HTTPUtils.ParseRequest(req);
			try
			{
				StreamManager.Instance.ReportObsError("capture_error");
				StreamManager.Instance = null;
			}
			catch (Exception ex)
			{
				Logger.Error("Exception in ReportObsHandler");
				Logger.Error(ex.ToString());
			}
		}

		// Token: 0x060019A9 RID: 6569 RVA: 0x00099324 File Offset: 0x00097524
		internal static void ObsStatusHandler(HttpListenerRequest req, HttpListenerResponse res)
		{
			Logger.Info("Got ObsStatus {0} request from {1}", new object[]
			{
				req.HttpMethod,
				req.RemoteEndPoint.ToString()
			});
			try
			{
				RequestData requestData = HTTPUtils.ParseRequest(req);
				if (requestData.Data.Count > 0 && requestData.Data.AllKeys[0] == "Error")
				{
					if (!StreamManager.sStopInitOBSQueue)
					{
						if (string.Equals(requestData.Data[0], "OBSAlreadyRunning", StringComparison.InvariantCulture))
						{
							StreamManager.sStopInitOBSQueue = true;
						}
						if (StreamManager.Instance != null)
						{
							new Thread((ThreadStart)delegate
							{
								StreamManager.Instance.ReportObsError(requestData.Data[0]);
							})
							{
								IsBackground = true
							}.Start();
						}
					}
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Exception in ObsStatus");
				Logger.Error(ex.ToString());
			}
		}

		// Token: 0x060019AA RID: 6570 RVA: 0x00099414 File Offset: 0x00097614
		internal static string GetRedirectedUrl(string url)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
			httpWebRequest.Method = "GET";
			httpWebRequest.AllowAutoRedirect = true;
			string text = "Bluestacks/" + RegistryManager.Instance.ClientVersion;
			httpWebRequest.UserAgent = "Mozilla/5.0 (Windows NT 6.2; WOW64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/49.0.2623.110 Safari/537.36 " + text;
			httpWebRequest.Headers.Add("x_oem", RegistryManager.Instance.Oem);
			httpWebRequest.Headers.Set("x_email", RegistryManager.Instance.RegisteredEmail);
			httpWebRequest.Headers.Add("x_guid", RegistryManager.Instance.UserGuid);
			httpWebRequest.Headers.Add("x_prod_ver", RegistryManager.Instance.Version);
			httpWebRequest.Headers.Add("x_home_app_ver", RegistryManager.Instance.ClientVersion);
			string text2;
			try
			{
				using (HttpWebResponse httpWebResponse = httpWebRequest.GetResponse() as HttpWebResponse)
				{
					using (Stream responseStream = httpWebResponse.GetResponseStream())
					{
						using (StreamReader streamReader = new StreamReader(responseStream, Encoding.UTF8))
						{
							JObject jobject = JObject.Parse(streamReader.ReadToEnd());
							if (jobject["success"].ToObject<bool>())
							{
								text2 = jobject["file_url"].ToString();
							}
							else
							{
								text2 = null;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Error in getting redirected url for BTV " + ex.ToString());
				text2 = null;
			}
			return text2;
		}

		// Token: 0x060019AB RID: 6571 RVA: 0x000995B8 File Offset: 0x000977B8
		internal static bool ExtractBTv(string downloadPath)
		{
			try
			{
				if (File.Exists(downloadPath))
				{
					if (MiscUtils.Extract7Zip(downloadPath, RegistryManager.Instance.UserDefinedDir) == 0)
					{
						return true;
					}
					Logger.Error("Could not extract BTv zip file.");
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Could not extract BTv zip file. Error: " + ex.ToString());
			}
			return false;
		}

		// Token: 0x060019AC RID: 6572 RVA: 0x0009961C File Offset: 0x0009781C
		public void StartPingBTVThread()
		{
			object obj = this.sPingBTVLock;
			lock (obj)
			{
				Logger.Info("Starting btv ping thread");
				for (;;)
				{
					this.PingBTV();
					if (this.sStopPingBTVThread)
					{
						break;
					}
					Thread.Sleep(5000);
				}
			}
		}

		// Token: 0x060019AD RID: 6573 RVA: 0x00011558 File Offset: 0x0000F758
		public void ShowStreamWindow()
		{
			if (!ProcessUtils.FindProcessByName("BlueStacksTV"))
			{
				this.StartBlueStacksTV();
				return;
			}
			BTVManager.SendBTVAsyncRequest("showstreamwindow", null);
		}

		// Token: 0x060019AE RID: 6574 RVA: 0x00011578 File Offset: 0x0000F778
		public void HideStreamWindow()
		{
			if (ProcessUtils.FindProcessByName("BlueStacksTV"))
			{
				BTVManager.SendBTVAsyncRequest("hidestreamwindow", null);
			}
		}

		// Token: 0x060019AF RID: 6575 RVA: 0x00011591 File Offset: 0x0000F791
		public void HideStreamWindowFromTaskbar()
		{
			BTVManager.SendBTVAsyncRequest("hidestreamwindowfromtaskbar", null);
		}

		// Token: 0x060019B0 RID: 6576 RVA: 0x00099674 File Offset: 0x00097874
		public static void GetStreamDimensionInfo(out int startX, out int startY, out int width, out int height)
		{
			Point p = default(Point);
			MainWindow activatedWindow = null;
			if (BlueStacksUIUtils.DictWindows.Count > 0)
			{
				activatedWindow = BlueStacksUIUtils.DictWindows.Values.First<MainWindow>();
			}
			activatedWindow.Dispatcher.Invoke(new Action(delegate
			{
				p = activatedWindow.mFrontendGrid.TranslatePoint(new Point(0.0, 0.0), activatedWindow.mFrontendGrid);
			}), new object[0]);
			startX = Convert.ToInt32(p.X) * SystemUtils.GetDPI() / 96;
			startY = Convert.ToInt32(p.Y) * SystemUtils.GetDPI() / 96;
			width = (int)activatedWindow.mFrontendGrid.ActualWidth * SystemUtils.GetDPI() / 96;
			height = (int)activatedWindow.mFrontendGrid.ActualHeight * SystemUtils.GetDPI() / 96;
		}

		// Token: 0x060019B1 RID: 6577 RVA: 0x00099750 File Offset: 0x00097950
		public void PingBTV()
		{
			bool flag = false;
			bool flag2 = false;
			try
			{
				string text = BTVManager.SendBTVRequest("ping", null);
				JArray.Parse(text);
				JObject jobject = JObject.Parse(text[0].ToString(CultureInfo.InvariantCulture));
				if (jobject["success"].ToObject<bool>())
				{
					flag = jobject["recording"].ToObject<bool>();
					flag2 = jobject["streaming"].ToObject<bool>();
				}
				Logger.Info("Ping BTV response recording: {0}, streaming: {1}", new object[] { flag, flag2 });
				this.sStopPingBTVThread = false;
			}
			catch (Exception ex)
			{
				this.sStopPingBTVThread = true;
				Logger.Error("PingBTV : {0}", new object[] { ex.Message });
			}
			this.sRecording = flag;
			this.sStreaming = flag2;
		}

		// Token: 0x060019B2 RID: 6578 RVA: 0x00099830 File Offset: 0x00097A30
		public void SetFrontendPosition(int width, int height, bool isPortrait)
		{
			if (ProcessUtils.FindProcessByName("BlueStacksTV"))
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>
				{
					{
						"width",
						width.ToString(CultureInfo.InvariantCulture)
					},
					{
						"height",
						height.ToString(CultureInfo.InvariantCulture)
					},
					{
						"isPortrait",
						isPortrait.ToString(CultureInfo.InvariantCulture)
					}
				};
				BTVManager.SendBTVRequest("setfrontendposition", dictionary);
			}
		}

		// Token: 0x060019B3 RID: 6579 RVA: 0x000998A0 File Offset: 0x00097AA0
		public void WindowResized()
		{
			if (ProcessUtils.FindProcessByName("BlueStacksTV"))
			{
				try
				{
					BTVManager.SendBTVRequest("windowresized", null);
				}
				catch (Exception ex)
				{
					Logger.Error("{0}", new object[] { ex });
				}
			}
		}

		// Token: 0x060019B4 RID: 6580 RVA: 0x0001159E File Offset: 0x0000F79E
		public void StreamStarted()
		{
			BTVManager.sWritingToFile = true;
			this.sRecording = true;
			this.sStreaming = true;
		}

		// Token: 0x060019B5 RID: 6581 RVA: 0x000115B4 File Offset: 0x0000F7B4
		public void StreamStopped()
		{
			BTVManager.sWritingToFile = false;
			this.sStreaming = false;
			this.sRecording = false;
			BTVManager.RestrictWindowResize(false);
		}

		// Token: 0x060019B6 RID: 6582 RVA: 0x000115D0 File Offset: 0x0000F7D0
		public void RecordStarted()
		{
			BTVManager.sWritingToFile = true;
			this.sRecording = true;
			this.sWasRecording = true;
		}

		// Token: 0x060019B7 RID: 6583 RVA: 0x000998F0 File Offset: 0x00097AF0
		public void SetConfig()
		{
			int num;
			int num2;
			int num3;
			int num4;
			BTVManager.GetStreamDimensionInfo(out num, out num2, out num3, out num4);
			Dictionary<string, string> dictionary = new Dictionary<string, string>
			{
				{
					"startX",
					num.ToString(CultureInfo.InvariantCulture)
				},
				{
					"startY",
					num2.ToString(CultureInfo.InvariantCulture)
				},
				{
					"width",
					num3.ToString(CultureInfo.InvariantCulture)
				},
				{
					"height",
					num4.ToString(CultureInfo.InvariantCulture)
				}
			};
			BTVManager.SendBTVRequest("setconfig", dictionary);
		}

		// Token: 0x060019B8 RID: 6584 RVA: 0x000115E6 File Offset: 0x0000F7E6
		public void RecordStopped()
		{
			BTVManager.sWritingToFile = false;
			this.sRecording = false;
			BTVManager.RestrictWindowResize(false);
		}

		// Token: 0x060019B9 RID: 6585 RVA: 0x000115FB File Offset: 0x0000F7FB
		public void SendTabChangeData(string[] tabChangedData)
		{
			new Thread((ThreadStart)delegate
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>
				{
					{
						"type",
						tabChangedData[0]
					},
					{
						"name",
						tabChangedData[1]
					},
					{
						"data",
						tabChangedData[2]
					}
				};
				BTVManager.SendBTVRequest("tabchangeddata", dictionary);
			})
			{
				IsBackground = true
			}.Start();
		}

		// Token: 0x060019BA RID: 6586 RVA: 0x0009997C File Offset: 0x00097B7C
		public static void ReplayBufferSaved()
		{
			MainWindow mainWindow = null;
			if (BlueStacksUIUtils.DictWindows.Count > 0)
			{
				mainWindow = BlueStacksUIUtils.DictWindows.Values.First<MainWindow>();
			}
			mainWindow.Dispatcher.Invoke(new Action(delegate
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog
				{
					Filter = "Flash Video (*.flv)|*.flv",
					FilterIndex = 1,
					RestoreDirectory = true,
					FileName = "Replay"
				};
				if (saveFileDialog.ShowDialog() == DialogResult.OK)
				{
					string fileName = saveFileDialog.FileName;
					string text = "replay.flv";
					File.Copy(Path.Combine(RegistryManager.Instance.ClientInstallDir, text), fileName);
				}
			}), new object[0]);
		}

		// Token: 0x060019BB RID: 6587 RVA: 0x00011625 File Offset: 0x0000F825
		public void Stop()
		{
			if (this.sStreaming || this.sRecording)
			{
				BTVManager.SendBTVRequest("sessionswitch", null);
				this.sWasRecording = false;
			}
		}

		// Token: 0x060019BC RID: 6588 RVA: 0x0001164A File Offset: 0x0000F84A
		public void CloseBTV()
		{
			this.sWasRecording = false;
		}

		// Token: 0x060019BD RID: 6589 RVA: 0x00011653 File Offset: 0x0000F853
		public void CheckNewFiltersAvailable()
		{
			BTVManager.SendBTVRequest("checknewfilters", null);
		}

		// Token: 0x060019BE RID: 6590 RVA: 0x00011661 File Offset: 0x0000F861
		public static void SendBTVAsyncRequest(string request, Dictionary<string, string> data)
		{
			new Thread((ThreadStart)delegate
			{
				Logger.Info("Sending btv async request");
				BTVManager.SendBTVRequest(request, data);
			})
			{
				IsBackground = true
			}.Start();
		}

		// Token: 0x060019BF RID: 6591 RVA: 0x00011692 File Offset: 0x0000F892
		public static string SendBTVRequest(string _1, Dictionary<string, string> _2)
		{
			return "";
		}

		// Token: 0x060019C0 RID: 6592 RVA: 0x000999DC File Offset: 0x00097BDC
		public static void RestrictWindowResize(bool enable)
		{
			MainWindow activatedWindow = null;
			if (BlueStacksUIUtils.DictWindows.Count > 0)
			{
				activatedWindow = BlueStacksUIUtils.DictWindows.Values.First<MainWindow>();
			}
			activatedWindow.Dispatcher.Invoke(new Action(delegate
			{
				activatedWindow.RestrictWindowResize(enable);
			}), new object[0]);
		}

		// Token: 0x060019C1 RID: 6593 RVA: 0x00099A44 File Offset: 0x00097C44
		public void RecordVideoOfApp()
		{
			if (StreamManager.Instance == null)
			{
				StreamManager.Instance = new StreamManager(BlueStacksUIUtils.DictWindows.Values.First<MainWindow>());
			}
			string text;
			string text2;
			StreamManager.GetStreamConfig(out text, out text2);
			StreamManager.Instance.Init(text, text2);
			StreamManager.Instance.SetHwnd(text);
			StreamManager.Instance.EnableVideoRecording(true);
			StreamManager.Instance.StartObs();
			StreamManager.Instance.StartRecordForVideo();
		}

		// Token: 0x060019C2 RID: 6594 RVA: 0x00011699 File Offset: 0x0000F899
		private void StopRecordVideo()
		{
			StreamManager.Instance.StopRecord();
		}

		// Token: 0x060019C3 RID: 6595 RVA: 0x000047D2 File Offset: 0x000029D2
		internal void RecordStartedVideo()
		{
		}

		// Token: 0x060019C4 RID: 6596 RVA: 0x000116A5 File Offset: 0x0000F8A5
		public void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
				this.disposedValue = true;
			}
		}

		// Token: 0x060019C5 RID: 6597 RVA: 0x00099AB0 File Offset: 0x00097CB0
		~BTVManager()
		{
			this.Dispose(false);
		}

		// Token: 0x060019C6 RID: 6598 RVA: 0x000116B8 File Offset: 0x0000F8B8
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x04001030 RID: 4144
		private static volatile BTVManager instance;

		// Token: 0x04001031 RID: 4145
		private static object syncRoot = new object();

		// Token: 0x04001032 RID: 4146
		public bool sStreaming;

		// Token: 0x04001033 RID: 4147
		public static string sNetwork = "twitch";

		// Token: 0x04001034 RID: 4148
		public bool sRecording;

		// Token: 0x04001035 RID: 4149
		public bool sWasRecording;

		// Token: 0x04001036 RID: 4150
		public bool sStopPingBTVThread;

		// Token: 0x04001037 RID: 4151
		public object sPingBTVLock = new object();

		// Token: 0x04001038 RID: 4152
		private CustomMessageWindow sWindow;

		// Token: 0x04001039 RID: 4153
		private bool sDownloading;

		// Token: 0x0400103A RID: 4154
		private LegacyDownloader sDownloader;

		// Token: 0x0400103B RID: 4155
		private static string sBTvUrl = "https://cloud.bluestacks.com/bs4/btv/GetBTVFile";

		// Token: 0x0400103C RID: 4156
		private bool disposedValue;
	}
}

