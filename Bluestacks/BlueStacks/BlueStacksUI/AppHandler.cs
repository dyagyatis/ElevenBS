using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Xml;
using System.Xml.Serialization;
using BlueStacks.Common;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020002A5 RID: 677
	public class AppHandler
	{
		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06001942 RID: 6466 RVA: 0x0001112C File Offset: 0x0000F32C
		// (set) Token: 0x06001943 RID: 6467 RVA: 0x00011134 File Offset: 0x0000F334
		public SerializableDictionary<string, DateTime> CdnAppdict { get; set; } = new SerializableDictionary<string, DateTime>();

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06001944 RID: 6468 RVA: 0x0001113D File Offset: 0x0000F33D
		// (set) Token: 0x06001945 RID: 6469 RVA: 0x00011145 File Offset: 0x0000F345
		public string mLastAppDisplayed { get; set; } = string.Empty;

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06001946 RID: 6470 RVA: 0x0001114E File Offset: 0x0000F34E
		// (set) Token: 0x06001947 RID: 6471 RVA: 0x00011156 File Offset: 0x0000F356
		public string mLastRunAppSentForSynced { get; set; } = string.Empty;

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06001948 RID: 6472 RVA: 0x0001115F File Offset: 0x0000F35F
		// (set) Token: 0x06001949 RID: 6473 RVA: 0x00011167 File Offset: 0x0000F367
		public string mAppDisplayedOccured { get; set; } = string.Empty;

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x0600194A RID: 6474 RVA: 0x00011170 File Offset: 0x0000F370
		public static List<string> ListIgnoredApps { get; } = new List<string>
		{
			"tv.gamepop.home", "com.pop.store", "com.pop.store51", "com.bluestacks.s2p5105", "com.bluestacks.help", "mpi.v23", "com.google.android.gms", "com.google.android.gsf.login", "com.android.deskclock", "me.onemobile.android",
			"me.onemobile.lite.android", "android.rk.RockVideoPlayer.RockVideoPlayer", "com.bluestacks.chartapp", "com.bluestacks.setupapp", "com.android.gallery3d", "com.bluestacks.keymappingtool", "com.baidu.appsearch", "com.bluestacks.s2p", "com.bluestacks.windowsfilemanager", "com.android.quicksearchbox",
			"com.bluestacks.setup", "com.bluestacks.appsettings", "mpi.v23", "com.bluestacks.setup", "com.bluestacks.gamepophome", "com.bluestacks.appfinder", "com.android.providers.downloads.ui", "com.google.android.instantapps.supervisor"
		};

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x0600194B RID: 6475 RVA: 0x00011177 File Offset: 0x0000F377
		// (set) Token: 0x0600194C RID: 6476 RVA: 0x0009713C File Offset: 0x0009533C
		public bool IsOneTimeSetupCompleted
		{
			get
			{
				if (RegistryManager.Instance.InstallationType == InstallationTypes.GamingEdition && GameConfig.Instance.AppGenericAction == GenericAction.InstallCDN)
				{
					return true;
				}
				if (!this.mIsOneTimeSetupCompleted)
				{
					this.StartOTSCheckThread();
				}
				return this.mIsOneTimeSetupCompleted;
			}
			set
			{
				this.mIsOneTimeSetupCompleted = value;
				this.ParentWindow.EngineInstanceRegistry.IsOneTimeSetupDone = value;
				Logger.Info("One time setup completed. Will perform tasks now");
				object obj = this.sOTSLock;
				lock (obj)
				{
					Logger.Info("Performing OTS completed tasks");
					if (value && this.EventOnOneTimeSetupCompleted != null)
					{
						this.EventOnOneTimeSetupCompleted(this.ParentWindow, new EventArgs());
						this.EventOnOneTimeSetupCompleted = null;
					}
				}
			}
		}

		// Token: 0x0600194D RID: 6477 RVA: 0x000971C4 File Offset: 0x000953C4
		private void StartOTSCheckThread()
		{
			if (this.mOtsCheckThread == null)
			{
				object obj = this.mOtsCheckLock;
				lock (obj)
				{
					if (this.mOtsCheckThread == null)
					{
						try
						{
							this.mOtsCheckThread = new Thread((ThreadStart)delegate
							{
								Logger.Info("Checking for if OTS completed");
								while (!this.mIsOneTimeSetupCompleted)
								{
									this.CheckingOneTimeSetupCompleted();
									Thread.Sleep(2 * this.oneSecond);
								}
							});
							this.mOtsCheckThread.IsBackground = true;
							this.mOtsCheckThread.Start();
						}
						catch (Exception ex)
						{
							Logger.Error("Failed to create ots check thread.");
							Logger.Error(ex.ToString());
						}
					}
				}
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x0600194E RID: 6478 RVA: 0x000111A9 File Offset: 0x0000F3A9
		// (set) Token: 0x0600194F RID: 6479 RVA: 0x000111B1 File Offset: 0x0000F3B1
		public bool IsGuestReady
		{
			get
			{
				return this.mIsGuestReady;
			}
			set
			{
				this.mIsGuestReady = value;
				if (this.mIsGuestReady)
				{
					this.SignalGuestReady();
				}
			}
		}

		// Token: 0x06001950 RID: 6480 RVA: 0x00097254 File Offset: 0x00095454
		private void SignalGuestReady()
		{
			if (!FeatureManager.Instance.IsCustomUIForNCSoft)
			{
				Logger.Info("Boot install: Signal Guest Ready");
				this.ParentWindow.GuestBoot_Completed();
				return;
			}
			this.ParentWindow.Utils.sBootCheckTimer.Enabled = false;
			this.ParentWindow.mEnableLaunchPlayForNCSoft = true;
		}

		// Token: 0x06001951 RID: 6481 RVA: 0x000972A8 File Offset: 0x000954A8
		private void CheckingOneTimeSetupCompleted()
		{
			try
			{
				string text = JObject.Parse(HTTPUtils.SendRequestToGuest("isOTSCompleted", null, this.ParentWindow.mVmName, 1000, null, false, 1, 0, "bgp64"))["result"].ToString();
				if (text.Equals("ok", StringComparison.InvariantCultureIgnoreCase))
				{
					Logger.Info("OTS result: {0}", new object[] { text });
					this.IsOneTimeSetupCompleted = true;
				}
			}
			catch (Exception ex)
			{
				Logger.Warning("Exception in checking OneTimeSetupCompleted with vmName {0}. Err: {1}", new object[]
				{
					this.ParentWindow.mVmName,
					ex.Message
				});
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06001952 RID: 6482 RVA: 0x000111C8 File Offset: 0x0000F3C8
		// (set) Token: 0x06001953 RID: 6483 RVA: 0x000111D0 File Offset: 0x0000F3D0
		public string SwitchWhenPackageNameRecieved
		{
			get
			{
				return this.mSwitchWhenPackageNameRecieved;
			}
			set
			{
				this.mSwitchWhenPackageNameRecieved = value;
				if (!string.IsNullOrEmpty(this.mSwitchWhenPackageNameRecieved) && this.mSwitchWhenPackageNameRecieved.Equals(this.mLastAppDisplayed, StringComparison.InvariantCultureIgnoreCase))
				{
					this.AppLaunched(this.mSwitchWhenPackageNameRecieved, true);
				}
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06001954 RID: 6484 RVA: 0x00011207 File Offset: 0x0000F407
		// (set) Token: 0x06001955 RID: 6485 RVA: 0x0001120F File Offset: 0x0000F40F
		public EventHandler<EventArgs> EventOnOneTimeSetupCompleted { get; set; }

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06001956 RID: 6486 RVA: 0x00011218 File Offset: 0x0000F418
		// (set) Token: 0x06001957 RID: 6487 RVA: 0x0001121F File Offset: 0x0000F41F
		public static EventHandler<EventArgs> EventOnAppDisplayed { get; set; }

		// Token: 0x06001958 RID: 6488 RVA: 0x00097354 File Offset: 0x00095554
		internal AppHandler(MainWindow window)
		{
			this.ParentWindow = window;
			string cdnappsTimeStamp = RegistryManager.Instance.CDNAppsTimeStamp;
			if (!string.IsNullOrEmpty(cdnappsTimeStamp))
			{
				using (XmlReader xmlReader = XmlReader.Create(new StringReader(cdnappsTimeStamp)))
				{
					XmlSerializer xmlSerializer = new XmlSerializer(typeof(SerializableDictionary<string, DateTime>));
					this.CdnAppdict = (SerializableDictionary<string, DateTime>)xmlSerializer.Deserialize(xmlReader);
				}
			}
			this.mIsOneTimeSetupCompleted = this.ParentWindow.EngineInstanceRegistry.IsOneTimeSetupDone;
		}

		// Token: 0x06001959 RID: 6489 RVA: 0x00097450 File Offset: 0x00095650
		public bool IsAppInstalled(string package)
		{
			bool flag = false;
			string text;
			if (new JsonParser(this.ParentWindow.mVmName).IsAppInstalled(package, out text))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600195A RID: 6490 RVA: 0x0009747C File Offset: 0x0009567C
		public bool IsAppInstalled(string package, out string version)
		{
			bool flag = false;
			if (new JsonParser(this.ParentWindow.mVmName).IsAppInstalled(package, out version))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600195B RID: 6491 RVA: 0x000974A8 File Offset: 0x000956A8
		public void AppLaunched(string packageName, bool forced = false)
		{
			object obj = this.sLockObject;
			lock (obj)
			{
				if (!this.ParentWindow.mClosed)
				{
					if ((packageName == BlueStacksUIUtils.sUserAccountPackageName || packageName == "com.android.vending") && this.mSwitchWhenPackageNameRecieved == "com.android.vending")
					{
						packageName = this.mSwitchWhenPackageNameRecieved;
						if (string.Compare(this.mLastRunAppSentForSynced, packageName, StringComparison.OrdinalIgnoreCase) == 0)
						{
							this.mSwitchWhenPackageNameRecieved = "";
						}
					}
					if (forced || !string.Equals(packageName, this.mLastAppDisplayed, StringComparison.InvariantCultureIgnoreCase))
					{
						if (!this.mIsOneTimeSetupCompleted)
						{
							if (!string.IsNullOrEmpty(packageName) && (packageName.StartsWith("com.google.android.gms", StringComparison.InvariantCultureIgnoreCase) || packageName.Equals("com.google.android.setupwizard", StringComparison.InvariantCultureIgnoreCase)))
							{
								this.StartOTSCheckThread();
							}
						}
						else
						{
							Logger.Info("SwitchWhenPackageNameRecieved: {0}", new object[] { this.mSwitchWhenPackageNameRecieved });
							this.ParentWindow.ShowLoadingGrid(false);
							bool receivedFromImap = string.Compare(this.mLastRunAppSentForSynced, packageName, StringComparison.OrdinalIgnoreCase) == 0;
							if (receivedFromImap)
							{
								this.mLastRunAppSentForSynced = "";
							}
							if (!string.IsNullOrEmpty(this.mSwitchWhenPackageNameRecieved) && string.Equals(packageName, this.mSwitchWhenPackageNameRecieved, StringComparison.OrdinalIgnoreCase))
							{
								this.mSwitchWhenPackageNameRecieved = string.Empty;
								if (AppHandler.EventOnAppDisplayed == null)
								{
									this.ParentWindow.Dispatcher.Invoke(new Action(delegate
									{
										this.ParentWindow.mTopBar.mAppTabButtons.GoToTab(packageName, receivedFromImap, false);
										Publisher.PublishMessage(BrowserControlTags.tabSwitched, this.ParentWindow.mVmName, new JObject(new JProperty("PackageName", packageName)));
									}), new object[0]);
								}
								else
								{
									EventHandler<EventArgs> eventOnAppDisplayed = AppHandler.EventOnAppDisplayed;
									AppHandler.EventOnAppDisplayed = null;
									eventOnAppDisplayed(this.ParentWindow, new EventArgs());
								}
							}
							else if (this.mDefaultLauncher.Equals(packageName, StringComparison.InvariantCultureIgnoreCase))
							{
								if (!FeatureManager.Instance.IsCustomUIForDMM)
								{
									Logger.Info("Assuming app is crashed/exited going to last tab");
									this.ParentWindow.Dispatcher.Invoke(new Action(delegate
									{
										if (this.ParentWindow.mFrontendGrid != null)
										{
											if (this.ParentWindow.mFrontendGrid.Parent as Grid == this.ParentWindow.FrontendParentGrid)
											{
												if (this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab != null && this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab.mTabType == TabType.AppTab)
												{
													this.ParentWindow.mTopBar.mAppTabButtons.CloseTab(this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab.TabKey, false, false, true, false, packageName);
												}
												if (RegistryManager.Instance.InstallationType == InstallationTypes.GamingEdition)
												{
													this.PerformGamingAction("", "");
													return;
												}
											}
											else
											{
												this.ParentWindow.mWelcomeTab.mFrontendPopupControl.HideWindow();
											}
										}
									}), new object[0]);
								}
							}
							else
							{
								AppIconModel icon = this.ParentWindow.mWelcomeTab.mHomeAppManager.GetAppIcon(packageName);
								if (icon != null)
								{
									this.ParentWindow.Dispatcher.Invoke(new Action(delegate
									{
										this.ParentWindow.mTopBar.mAppTabButtons.AddAppTab(icon.AppName, icon.PackageName, icon.ActivityName, icon.ImageName, true, false, receivedFromImap);
									}), new object[0]);
								}
							}
							this.mLastAppDisplayed = packageName;
						}
					}
				}
			}
		}

		// Token: 0x0600195C RID: 6492 RVA: 0x00011227 File Offset: 0x0000F427
		public void HandleAppDisplayed(string packageName)
		{
			if (string.Equals(packageName, this.mDefaultLauncher, StringComparison.InvariantCultureIgnoreCase))
			{
				Logger.Info("Home app is displayed...closing tab");
				this.ParentWindow.Dispatcher.Invoke(new Action(delegate
				{
					if (this.ParentWindow.mFrontendGrid != null && this.ParentWindow.mFrontendGrid.Parent as Grid == this.ParentWindow.FrontendParentGrid && this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab != null && this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab.mTabType == TabType.AppTab)
					{
						this.ParentWindow.mTopBar.mAppTabButtons.CloseTab(this.ParentWindow.mTopBar.mAppTabButtons.SelectedTab.TabKey, false, false, true, false, "");
					}
				}), new object[0]);
			}
		}

		// Token: 0x0600195D RID: 6493 RVA: 0x00011265 File Offset: 0x0000F465
		internal void GoHome()
		{
			ThreadPool.QueueUserWorkItem(delegate(object obj)
			{
				VmCmdHandler.RunCommand("home", this.ParentWindow.mVmName);
			});
		}

		// Token: 0x0600195E RID: 6494 RVA: 0x0009778C File Offset: 0x0009598C
		public string GetDefaultLauncher()
		{
			string text = "com.bluestacks.appmart";
			try
			{
				string text2 = HTTPUtils.SendRequestToGuest("getDefaultLauncher", null, this.ParentWindow.mVmName, 0, null, false, 1, 0, "bgp64");
				Logger.Info("GetDefaultLauncher response = " + text2);
				JObject jobject = JObject.Parse(text2);
				string text3 = jobject["result"].ToString().Trim();
				if (text3 == "ok")
				{
					text = jobject["defaultLauncher"].ToString().Trim();
				}
				else if (text3 == "error" && jobject["reason"].ToString().Trim() == "no default launcher")
				{
					text = "none";
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Exception in GetDefauntLauncher. Err." + ex.ToString());
			}
			return text;
		}

		// Token: 0x0600195F RID: 6495 RVA: 0x00011279 File Offset: 0x0000F479
		internal void StartCustomActivity(Dictionary<string, string> data)
		{
			ThreadPool.QueueUserWorkItem(delegate(object obj)
			{
				try
				{
					Logger.Info("Starting a custom activity");
					foreach (KeyValuePair<string, string> keyValuePair in data)
					{
						Logger.Debug("Data = {0} , {1}", new object[] { keyValuePair.Key, keyValuePair.Value });
					}
					HTTPUtils.SendRequestToGuest("customStartActivity", data, this.ParentWindow.mVmName, 0, null, false, 1, 0, "bgp64");
				}
				catch (Exception ex)
				{
					Logger.Error("Exception in launching custom activity. Err: " + ex.Message);
				}
			});
		}

		// Token: 0x06001960 RID: 6496 RVA: 0x0001129F File Offset: 0x0000F49F
		internal void SetDefaultLauncher(string launcherName)
		{
			ThreadPool.QueueUserWorkItem(delegate(object obj)
			{
				try
				{
					Dictionary<string, string> dictionary = new Dictionary<string, string> { { "d", launcherName } };
					string text = HTTPUtils.SendRequestToGuest("setDefaultLauncher", dictionary, this.ParentWindow.mVmName, 0, null, false, 1, 0, "bgp64");
					Logger.Info("Setlauncher res: {0}", new object[] { text });
					dictionary = new Dictionary<string, string> { { "arg", "" } };
					text = HTTPUtils.SendRequestToGuest("home", dictionary, this.ParentWindow.mVmName, 0, null, false, 1, 0, "bgp64");
					Logger.Info("the response for home command is {0}", new object[] { text });
				}
				catch (Exception ex)
				{
					Logger.Error("Exception in SetDefaultLauncher. Err:{0}", new object[] { ex.ToString() });
				}
			});
		}

		// Token: 0x06001961 RID: 6497 RVA: 0x00097874 File Offset: 0x00095A74
		internal void AppUninstalled(string package)
		{
			this.ParentWindow.mWelcomeTab.mHomeAppManager.RemoveAppAfterUninstall(package);
			this.ParentWindow.mTopBar.mAppTabButtons.CloseTab(package, false, false, true, false, "");
			if (AppConfigurationManager.Instance.VmAppConfig[this.ParentWindow.mVmName].ContainsKey(package))
			{
				if (AppConfigurationManager.Instance.VmAppConfig[this.ParentWindow.mVmName][package].IsForcedLandscapeEnabled)
				{
					Utils.SetCustomAppSize(this.ParentWindow.mVmName, package, ScreenMode.original);
					KMManager.SelectSchemeIfPresent(this.ParentWindow, "Portrait", "appuninstalled", false);
					AppConfigurationManager.Instance.VmAppConfig[this.ParentWindow.mVmName][package].IsForcedLandscapeEnabled = false;
				}
				if (AppConfigurationManager.Instance.VmAppConfig[this.ParentWindow.mVmName][package].IsForcedPortraitEnabled)
				{
					Utils.SetCustomAppSize(this.ParentWindow.mVmName, package, ScreenMode.original);
					KMManager.SelectSchemeIfPresent(this.ParentWindow, "Landscape", "appuninstalled", false);
					AppConfigurationManager.Instance.VmAppConfig[this.ParentWindow.mVmName][package].IsForcedPortraitEnabled = false;
				}
			}
		}

		// Token: 0x06001962 RID: 6498 RVA: 0x000979C8 File Offset: 0x00095BC8
		internal void AppInstalled(string package, bool isUpdate)
		{
			AppInfo appInfo = this.ParentWindow.mWelcomeTab.mHomeAppManager.AddAppIcon(package);
			JObject jobject = new JObject();
			jobject["PackageName"] = package;
			jobject["AppName"] = ((appInfo != null) ? appInfo.Name : null);
			jobject["IsGamepadCompatible"] = ((appInfo != null) ? new bool?(appInfo.IsGamepadCompatible) : null);
			JObject jobject2 = jobject;
			Publisher.PublishMessage(BrowserControlTags.appInstalled, this.ParentWindow.mVmName, jobject2);
			if (FeatureManager.Instance.IsShowAppRecommendations || !RegistryManager.Instance.IsPremium)
			{
				this.ParentWindow.mWelcomeTab.mHomeAppManager.UpdateRecommendedAppsInstallStatus(package);
			}
			GrmHandler.RefreshGrmIndication(package, this.ParentWindow.mVmName);
			GrmHandler.SendUpdateGrmPackagesToAndroid(this.ParentWindow.mVmName);
			GrmHandler.SendUpdateGrmPackagesToBrowser(this.ParentWindow.mVmName);
			GuidanceCloudInfoManager.Instance.AppsGuidanceCloudInfoRefresh();
			if (RegistryManager.Instance.FirstAppLaunchState == AppLaunchState.Fresh)
			{
				RegistryManager.Instance.FirstAppLaunchState = AppLaunchState.Installed;
			}
			if (!AppConfigurationManager.Instance.VmAppConfig[this.ParentWindow.mVmName].ContainsKey(package))
			{
				AppConfigurationManager.Instance.VmAppConfig[this.ParentWindow.mVmName][package] = new AppSettings();
			}
			if (!isUpdate)
			{
				AppConfigurationManager.Instance.VmAppConfig[this.ParentWindow.mVmName][package].IsAppOnboardingCompleted = false;
				AppConfigurationManager.Instance.VmAppConfig[this.ParentWindow.mVmName][package].IsGeneralAppOnBoardingCompleted = false;
			}
		}

		// Token: 0x06001963 RID: 6499 RVA: 0x000112C5 File Offset: 0x0000F4C5
		internal void UpdateDefaultLauncher()
		{
			ThreadPool.QueueUserWorkItem(delegate(object obj)
			{
				string text = this.GetDefaultLauncher();
				Logger.Info("DefaultLauncher " + text);
				if (text.Equals("none", StringComparison.InvariantCultureIgnoreCase))
				{
					text = "com.bluestacks.appmart";
					this.SetDefaultLauncher(text);
				}
				if (text.Equals("com.android.provision", StringComparison.InvariantCultureIgnoreCase))
				{
					text = "com.bluestacks.appmart";
				}
				this.mDefaultLauncher = text;
			});
		}

		// Token: 0x06001964 RID: 6500 RVA: 0x000112D9 File Offset: 0x0000F4D9
		internal void SendSearchPlayRequestAsync(string searchQuery)
		{
			ThreadPool.QueueUserWorkItem(delegate(object obj)
			{
				if (searchQuery.Contains("search::"))
				{
					searchQuery = searchQuery.Remove(0, 8);
				}
				VmCmdHandler.RunCommand(string.Format(CultureInfo.InvariantCulture, "searchplay {0}", new object[] { searchQuery }), this.ParentWindow.mVmName);
			});
		}

		// Token: 0x06001965 RID: 6501 RVA: 0x000112FF File Offset: 0x0000F4FF
		internal void LaunchPlayRequestAsync(string packageName)
		{
			ThreadPool.QueueUserWorkItem(delegate(object obj)
			{
				VmCmdHandler.RunCommand(string.Format(CultureInfo.InvariantCulture, "launchplay?pkgname={0}", new object[] { packageName }), this.ParentWindow.mVmName);
			});
		}

		// Token: 0x06001966 RID: 6502 RVA: 0x00011325 File Offset: 0x0000F525
		public void SendRunAppRequestAsync(string package, string activity = "", bool receivedFromImap = false)
		{
			ThreadPool.QueueUserWorkItem(delegate(object obj)
			{
				if (this.ParentWindow.SendClientActions && !receivedFromImap)
				{
					Dictionary<string, string> dictionary = new Dictionary<string, string>();
					Dictionary<string, string> dictionary2 = new Dictionary<string, string>
					{
						{ "EventAction", "RunApp" },
						{ "Package", package },
						{ "Activity", activity }
					};
					JsonSerializerSettings serializerSettings = Utils.GetSerializerSettings();
					serializerSettings.Formatting = Newtonsoft.Json.Formatting.None;
					dictionary.Add("operationData", JsonConvert.SerializeObject(dictionary2, serializerSettings));
					this.ParentWindow.mFrontendHandler.SendFrontendRequestAsync("handleClientOperation", dictionary);
				}
				if (receivedFromImap)
				{
					this.mLastRunAppSentForSynced = package;
					if (package == "com.android.vending")
					{
						this.mSwitchWhenPackageNameRecieved = package;
					}
				}
				if (string.IsNullOrEmpty(activity))
				{
					AppIconModel appIcon = this.ParentWindow.mWelcomeTab.mHomeAppManager.GetAppIcon(package);
					if (appIcon != null)
					{
						activity = appIcon.ActivityName;
					}
					if (string.IsNullOrEmpty(activity))
					{
						activity = ".Main";
						Logger.Info("Empty activity name ovveriding .Main for package: " + package);
					}
				}
				if (PackageActivityNames.ThirdParty.AllPUBGPackageNames.Contains(package))
				{
					string displayQualityPubg = RegistryManager.Instance.Guest[this.ParentWindow.mVmName].DisplayQualityPubg;
					string gamingResolutionPubg = RegistryManager.Instance.Guest[this.ParentWindow.mVmName].GamingResolutionPubg;
					if (string.Equals(displayQualityPubg, "-1", StringComparison.InvariantCulture) && string.Equals(gamingResolutionPubg, "1", StringComparison.InvariantCulture))
					{
						this.SendRunex(package, activity);
						return;
					}
					StringBuilder stringBuilder = new StringBuilder();
					using (JsonWriter jsonWriter = new JsonTextWriter(new StringWriter(stringBuilder)))
					{
						jsonWriter.WriteStartObject();
						if (string.Equals(RegistryManager.Instance.Guest[this.ParentWindow.mVmName].DisplayQualityPubg, "-1", StringComparison.InvariantCulture))
						{
							jsonWriter.WritePropertyName("renderqualitylevel");
							jsonWriter.WriteValue("0");
						}
						else
						{
							jsonWriter.WritePropertyName("renderqualitylevel");
							jsonWriter.WriteValue(RegistryManager.Instance.Guest[this.ParentWindow.mVmName].DisplayQualityPubg);
						}
						jsonWriter.WritePropertyName("contentscale");
						jsonWriter.WriteValue(RegistryManager.Instance.Guest[this.ParentWindow.mVmName].GamingResolutionPubg);
						jsonWriter.WriteEndObject();
					}
					Dictionary<string, string> dictionary3 = new Dictionary<string, string>
					{
						{
							"component",
							package + "/" + activity
						},
						{
							"extras",
							stringBuilder.ToString()
						}
					};
					string text = HTTPUtils.SendRequestToGuest("customStartActivity", dictionary3, this.ParentWindow.mVmName, 0, null, false, 1, 0, "bgp64");
					Logger.Info("The response we get is: " + text);
					return;
				}
				else
				{
					if (PackageActivityNames.ThirdParty.AllCallOfDutyPackageNames.Contains(package))
					{
						int num = int.Parse(RegistryManager.Instance.Guest[this.ParentWindow.mVmName].DisplayQualityCOD, CultureInfo.InvariantCulture);
						int num2 = int.Parse(RegistryManager.Instance.Guest[this.ParentWindow.mVmName].GamingResolutionCOD, CultureInfo.InvariantCulture);
						int num3 = int.Parse("1", CultureInfo.InvariantCulture);
						StringBuilder stringBuilder2 = new StringBuilder();
						using (JsonWriter jsonWriter2 = new JsonTextWriter(new StringWriter(stringBuilder2)))
						{
							jsonWriter2.WriteStartObject();
							if (string.Equals(num.ToString(CultureInfo.InvariantCulture), "-1", StringComparison.InvariantCulture))
							{
								jsonWriter2.WritePropertyName("QualityLevel");
								jsonWriter2.WriteValue(int.Parse("0", CultureInfo.InvariantCulture));
							}
							else
							{
								jsonWriter2.WritePropertyName("QualityLevel");
								jsonWriter2.WriteValue(num);
							}
							jsonWriter2.WritePropertyName("ResolutionHeight");
							jsonWriter2.WriteValue(num2);
							jsonWriter2.WritePropertyName("FrameRateLevel");
							jsonWriter2.WriteValue(num3);
							jsonWriter2.WriteEndObject();
						}
						Dictionary<string, string> dictionary4 = new Dictionary<string, string>
						{
							{
								"component",
								package + "/" + activity
							},
							{
								"extras",
								stringBuilder2.ToString()
							}
						};
						string text2 = HTTPUtils.SendRequestToGuest("customStartActivity", dictionary4, this.ParentWindow.mVmName, 0, null, false, 1, 0, "bgp64");
						Logger.Info("The response we get is: " + text2);
						return;
					}
					if ("com.android.chrome".Equals(package, StringComparison.InvariantCultureIgnoreCase))
					{
						HTTPUtils.SendRequestToGuest("launchchrome", null, this.ParentWindow.mVmName, 0, null, false, 1, 0, "bgp64");
						return;
					}
					this.SendRunex(package, activity);
					return;
				}
			});
		}

		// Token: 0x06001967 RID: 6503 RVA: 0x00011359 File Offset: 0x0000F559
		internal void SendRunex(string package, string activity)
		{
			VmCmdHandler.RunCommand(string.Format(CultureInfo.InvariantCulture, "runex {0}/{1}", new object[] { package, activity }), this.ParentWindow.mVmName);
		}

		// Token: 0x06001968 RID: 6504 RVA: 0x00011389 File Offset: 0x0000F589
		internal void StopAppRequest(string packageName)
		{
			ThreadPool.QueueUserWorkItem(delegate(object obj)
			{
				try
				{
					Logger.Info("Will send stop {0} request", new object[] { packageName });
					Dictionary<string, string> dictionary = new Dictionary<string, string> { { "appPackage", packageName } };
					string text = this.ParentWindow.mFrontendHandler.SendFrontendRequest("stopAppInfo", dictionary);
					Logger.Info("the response we get is {0}", new object[] { text });
					Logger.Info(VmCmdHandler.RunCommand(string.Format(CultureInfo.InvariantCulture, "StopApp {0}", new object[] { packageName }), this.ParentWindow.mVmName));
				}
				catch (Exception ex)
				{
					Logger.Error("Exception in StopAppRequest. Err : " + ex.ToString());
				}
			});
		}

		// Token: 0x06001969 RID: 6505 RVA: 0x000113AF File Offset: 0x0000F5AF
		internal void SendRequestToRemoveAccountAndCloseWindowASync(bool closeWindow = false)
		{
			ThreadPool.QueueUserWorkItem(delegate(object obj)
			{
				try
				{
					string text = HTTPUtils.SendRequestToGuest("removeAccountsInfo", null, this.ParentWindow.mVmName, 0, null, false, 1, 0, "bgp64");
					Logger.Info("Account removed response: " + text);
				}
				catch (Exception ex)
				{
					Logger.Error("Exception in removing account, Ex: " + ex.Message);
				}
				if (closeWindow)
				{
					this.ParentWindow.Dispatcher.Invoke(new Action(delegate
					{
						this.ParentWindow.ForceCloseWindow(false);
					}), new object[0]);
				}
			});
		}

		// Token: 0x0600196A RID: 6506 RVA: 0x00097B74 File Offset: 0x00095D74
		internal void WriteXMl(bool isAppInstall, string packageName, DateTime timestamp)
		{
			if (isAppInstall)
			{
				this.CdnAppdict[packageName] = timestamp;
				using (StringWriter stringWriter = new StringWriter())
				{
					new XmlSerializer(typeof(SerializableDictionary<string, DateTime>)).Serialize(stringWriter, this.CdnAppdict);
					RegistryManager.Instance.CDNAppsTimeStamp = stringWriter.ToString();
					return;
				}
			}
			if (this.CdnAppdict.ContainsKey(packageName))
			{
				this.CdnAppdict.Remove(packageName);
				using (StringWriter stringWriter2 = new StringWriter())
				{
					new XmlSerializer(typeof(SerializableDictionary<string, DateTime>)).Serialize(stringWriter2, this.CdnAppdict);
					RegistryManager.Instance.CDNAppsTimeStamp = stringWriter2.ToString();
				}
			}
		}

		// Token: 0x0600196B RID: 6507 RVA: 0x00097C44 File Offset: 0x00095E44
		internal void PerformGamingAction(string pkgName = "", string activityName = "")
		{
			GenericAction action;
			if (string.IsNullOrEmpty(pkgName))
			{
				pkgName = GameConfig.Instance.PkgName;
				activityName = GameConfig.Instance.ActivityName;
				action = GameConfig.Instance.AppGenericAction;
			}
			else
			{
				action = GenericAction.InstallPlay;
			}
			this.ParentWindow.Dispatcher.Invoke(new Action(delegate
			{
				if (this.IsAppInstalled(pkgName))
				{
					this.SendRunAppRequestAsync(pkgName, "", false);
					return;
				}
				if (action == GenericAction.InstallPlay)
				{
					this.LaunchPlayRequestAsync(pkgName);
				}
			}), new object[0]);
		}

		// Token: 0x04000FF5 RID: 4085
		private MainWindow ParentWindow;

		// Token: 0x04000FF9 RID: 4089
		private Thread mOtsCheckThread;

		// Token: 0x04000FFA RID: 4090
		private object mOtsCheckLock = new object();

		// Token: 0x04000FFB RID: 4091
		private int oneSecond = 1000;

		// Token: 0x04000FFD RID: 4093
		private bool mIsOneTimeSetupCompleted;

		// Token: 0x04000FFE RID: 4094
		private bool mIsGuestReady;

		// Token: 0x04000FFF RID: 4095
		internal bool mGuestReadyCheckStarted;

		// Token: 0x04001000 RID: 4096
		internal string mDefaultLauncher = "com.bluestacks.appmart";

		// Token: 0x04001001 RID: 4097
		private object sLockObject = new object();

		// Token: 0x04001002 RID: 4098
		private object sOTSLock = new object();

		// Token: 0x04001003 RID: 4099
		private string mSwitchWhenPackageNameRecieved = string.Empty;
	}
}

