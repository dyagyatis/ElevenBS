using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Timers;
using BlueStacks.Common;
using DiscordRPC;
using DiscordRPC.Message;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000130 RID: 304
	public class Discord : IDisposable
	{
		// Token: 0x06000C43 RID: 3139 RVA: 0x00009C5E File Offset: 0x00007E5E
		public Discord(MainWindow window)
		{
			this.ParentWindow = window;
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x00009C8E File Offset: 0x00007E8E
		internal void Init()
		{
			this.SetSystemAppsAndClientID();
			this.InitDiscordClient();
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x00009C9C File Offset: 0x00007E9C
		private void AssignTabChangeEventOnOpenedTabs()
		{
			if (this.ParentWindow != null)
			{
				this.ParentWindow.Dispatcher.Invoke(new Action(delegate
				{
					foreach (AppTabButton appTabButton in this.ParentWindow.mTopBar.mAppTabButtons.mDictTabs.Values.ToList<AppTabButton>())
					{
						if (appTabButton.EventOnTabChanged == null)
						{
							Logger.Info("discord attaching tab change event on tab.." + appTabButton.PackageName);
							this.AssignTabChangeEvent(appTabButton);
							if (appTabButton.IsSelected)
							{
								this.Tab_ChangeOrCreateEvent(null, new TabChangeEventArgs(appTabButton.AppName, appTabButton.PackageName, appTabButton.mTabType));
							}
						}
						else if (appTabButton.IsSelected)
						{
							this.Tab_ChangeOrCreateEvent(null, new TabChangeEventArgs(appTabButton.AppName, appTabButton.PackageName, appTabButton.mTabType));
						}
					}
				}), new object[0]);
			}
		}

		// Token: 0x06000C46 RID: 3142 RVA: 0x00009CC9 File Offset: 0x00007EC9
		private void RemoveTabChangeEventFromOpenedTabs()
		{
			if (this.ParentWindow != null)
			{
				this.ParentWindow.Dispatcher.Invoke(new Action(delegate
				{
					foreach (AppTabButton appTabButton in this.ParentWindow.mTopBar.mAppTabButtons.mDictTabs.Values.ToList<AppTabButton>())
					{
						if (appTabButton.EventOnTabChanged != null)
						{
							AppTabButton appTabButton2 = appTabButton;
							appTabButton2.EventOnTabChanged = (EventHandler<TabChangeEventArgs>)Delegate.Remove(appTabButton2.EventOnTabChanged, new EventHandler<TabChangeEventArgs>(this.Tab_ChangeOrCreateEvent));
						}
					}
				}), new object[0]);
			}
		}

		// Token: 0x06000C47 RID: 3143 RVA: 0x0004470C File Offset: 0x0004290C
		private void SetSystemAppsAndClientID()
		{
			if (PromotionObject.Instance != null)
			{
				this.mDiscordClientID = PromotionObject.Instance.DiscordClientID;
				this.mSystemApps = PromotionObject.Instance.AppSuggestionList.Where((AppSuggestionPromotion x) => string.Equals(x.AppLocation, "more_apps", StringComparison.InvariantCulture)).ToList<AppSuggestionPromotion>();
			}
		}

		// Token: 0x06000C48 RID: 3144 RVA: 0x00009CF6 File Offset: 0x00007EF6
		internal void RemoveAppFromTimestampList(string package)
		{
			if (this.mAppStartTimestamp.ContainsKey(package))
			{
				this.mAppStartTimestamp.Remove(package);
			}
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x00009D13 File Offset: 0x00007F13
		internal bool IsDiscordClientReady()
		{
			return this.mDiscordClient != null && this.mDiscordClient.IsInitialized && this.mIsDiscordConnected;
		}

		// Token: 0x06000C4A RID: 3146 RVA: 0x0004476C File Offset: 0x0004296C
		private void Tab_ChangeOrCreateEvent(object sender, TabChangeEventArgs e)
		{
			try
			{
				if (!string.Equals(this.mPreviousAppPackage, e.PackageName, StringComparison.InvariantCulture) && this.IsDiscordClientReady())
				{
					Logger.Info("Discord tab changed event. PkgName: {0}, AppName: {1}", new object[] { e.PackageName, e.AppName });
					RichPresence richPresence = new RichPresence();
					TabType tabType = e.TabType;
					if (tabType != TabType.AppTab)
					{
						if (tabType - TabType.WebTab <= 1)
						{
							if (e.PackageName.Contains("bluestacks") && e.PackageName.Contains("appcenter"))
							{
								richPresence.State = "Searching";
								richPresence.Details = "Google Play Store";
								richPresence.Assets = new global::DiscordRPC.Assets
								{
									LargeImageKey = "bstk-logo",
									LargeImageText = "BlueStacks",
									SmallImageKey = "com_android_vending",
									SmallImageText = "Google Play"
								};
							}
							else
							{
								richPresence.State = "In Lobby";
								richPresence.Details = "About to start a game";
								richPresence.Assets = new global::DiscordRPC.Assets
								{
									LargeImageKey = "bstk-logo",
									LargeImageText = "BlueStacks",
									SmallImageKey = "",
									SmallImageText = ""
								};
							}
						}
					}
					else if (this.mSystemApps.Any((AppSuggestionPromotion _) => object.Equals(_.AppPackage == e.PackageName, StringComparison.InvariantCulture)))
					{
						richPresence.State = "In Lobby";
						richPresence.Details = "About to start a game";
						richPresence.Assets = new global::DiscordRPC.Assets
						{
							LargeImageKey = "bstk-logo",
							LargeImageText = "BlueStacks",
							SmallImageKey = "",
							SmallImageText = ""
						};
					}
					else if (e.PackageName.Contains("android.vending"))
					{
						richPresence.State = "Searching";
						richPresence.Details = "Google Play Store";
						richPresence.Assets = new global::DiscordRPC.Assets
						{
							LargeImageKey = "bstk-logo",
							LargeImageText = "BlueStacks",
							SmallImageKey = "com_android_vending",
							SmallImageText = "Google Play"
						};
					}
					else
					{
						if (this.mAppStartTimestamp.ContainsKey(e.PackageName))
						{
							richPresence.Timestamps = this.mAppStartTimestamp[e.PackageName];
						}
						else
						{
							richPresence.Timestamps = Timestamps.Now;
							this.mAppStartTimestamp.Add(e.PackageName, Timestamps.Now);
						}
						richPresence.State = "Playing";
						richPresence.Details = e.AppName;
						richPresence.Assets = new global::DiscordRPC.Assets
						{
							LargeImageKey = this.GetMD5HashFromPackageName(e.PackageName),
							LargeImageText = e.AppName,
							SmallImageKey = "bstk-logo",
							SmallImageText = "BlueStacks"
						};
					}
					this.SetPresence(richPresence);
					this.mPreviousAppPackage = e.PackageName;
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Error while setting presence in discord with exception : {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06000C4B RID: 3147 RVA: 0x00044AB4 File Offset: 0x00042CB4
		private string GetMD5HashFromPackageName(string package)
		{
			string text = new _MD5
			{
				Value = package
			}.FingerPrint.ToLower(CultureInfo.InvariantCulture);
			Logger.Info("Md5 hash for package name: {0}..is {1}", new object[] { package, text });
			return text;
		}

		// Token: 0x06000C4C RID: 3148 RVA: 0x00009D32 File Offset: 0x00007F32
		internal void AssignTabChangeEvent(AppTabButton button)
		{
			if (button.EventOnTabChanged == null)
			{
				button.EventOnTabChanged = (EventHandler<TabChangeEventArgs>)Delegate.Combine(button.EventOnTabChanged, new EventHandler<TabChangeEventArgs>(this.Tab_ChangeOrCreateEvent));
			}
		}

		// Token: 0x06000C4D RID: 3149 RVA: 0x00044AF8 File Offset: 0x00042CF8
		private void InitDiscordClient()
		{
			try
			{
				if (this.mDiscordClient == null)
				{
					Logger.Info("Initing discord");
					this.mDiscordClient = new DiscordRpcClient(this.mDiscordClientID);
					this.mDiscordClient.OnReady += delegate(object sender, ReadyMessage msg)
					{
						Logger.Info("Connected to discord with user {0}", new object[] { msg.User.Username });
					};
					this.mDiscordClient.OnPresenceUpdate += this.Client_OnPresenceUpdate;
					this.mDiscordClient.OnError += this.Client_OnError;
					this.mDiscordClient.OnConnectionFailed += this.Client_OnConnectionFailed;
					this.mDiscordClient.OnConnectionEstablished += this.Client_OnConnectionEstablished;
					this.mDiscordClientInvokeTimer = new Timer(150.0);
					this.mDiscordClientInvokeTimer.Elapsed += delegate(object sender, ElapsedEventArgs evt)
					{
						this.mDiscordClient.Invoke();
					};
					this.mDiscordClientInvokeTimer.Start();
					bool flag = this.mDiscordClient.Initialize();
					Logger.Info("Discord client init: {0}", new object[] { flag });
				}
			}
			catch (Exception ex)
			{
				Logger.Info("Exception in Discord init. ex:  " + ex.ToString());
			}
		}

		// Token: 0x06000C4E RID: 3150 RVA: 0x00044C44 File Offset: 0x00042E44
		private void Client_OnPresenceUpdate(object sender, PresenceMessage args)
		{
			string text = "Discord presence has been updated with details.";
			string text2;
			if (args == null)
			{
				text2 = null;
			}
			else
			{
				RichPresence presence = args.Presence;
				text2 = ((presence != null) ? presence.Details : null);
			}
			Logger.Info(text + text2);
			if (args.Presence.Assets.LargeImageKey == null)
			{
				RichPresence richPresence = args.Presence.Clone();
				richPresence.Assets.LargeImageKey = "bstk-logo";
				richPresence.Assets.SmallImageKey = "";
				richPresence.Assets.SmallImageText = "";
				this.SetPresence(richPresence);
			}
		}

		// Token: 0x06000C4F RID: 3151 RVA: 0x00009D5E File Offset: 0x00007F5E
		private void SetPresence(RichPresence presence)
		{
			if (this.mDiscordClient != null && this.mDiscordClient.IsInitialized)
			{
				this.mDiscordClient.SetPresence(presence);
				return;
			}
			Logger.Warning("SetPresence called without a client being inited");
		}

		// Token: 0x06000C50 RID: 3152 RVA: 0x00044CD0 File Offset: 0x00042ED0
		private void Client_OnConnectionEstablished(object sender, ConnectionEstablishedMessage args)
		{
			Logger.Info("Discord connection Established");
			this.mIsDiscordConnected = true;
			this.AssignTabChangeEventOnOpenedTabs();
			ClientStats.SendMiscellaneousStatsAsync("DiscordConnected", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, RegistryManager.Instance.RegisteredEmail, Oem.Instance.OEM, null, null, null, null);
		}

		// Token: 0x06000C51 RID: 3153 RVA: 0x00044D2C File Offset: 0x00042F2C
		private void Client_OnConnectionFailed(object sender, ConnectionFailedMessage args)
		{
			Logger.Info("Discord connection failed. ErrorCode: {0}", new object[] { args.Type });
			this.mIsDiscordConnected = false;
			this.Dispose();
			ClientStats.SendMiscellaneousStatsAsync("DiscordNotConnected", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, RegistryManager.Instance.RegisteredEmail, Oem.Instance.OEM, null, null, null, null);
		}

		// Token: 0x06000C52 RID: 3154 RVA: 0x00009D8C File Offset: 0x00007F8C
		private void Client_OnError(object sender, ErrorMessage args)
		{
			Logger.Info("Discord client error. ErrorCode: {0}, Message: {1}", new object[] { args.Code, args.Message });
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x00009DB5 File Offset: 0x00007FB5
		internal void ToggleDiscordState(bool state)
		{
			if (state)
			{
				if (this.mDiscordClient == null)
				{
					this.Init();
					return;
				}
			}
			else
			{
				this.Dispose();
			}
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x00044D9C File Offset: 0x00042F9C
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
				if (this.mDiscordClient != null)
				{
					this.mDiscordClient.OnPresenceUpdate -= this.Client_OnPresenceUpdate;
					this.mDiscordClient.OnError -= this.Client_OnError;
					this.mDiscordClient.OnConnectionFailed -= this.Client_OnConnectionFailed;
					this.mDiscordClient.OnConnectionEstablished -= this.Client_OnConnectionEstablished;
					this.mDiscordClient.Dispose();
					this.RemoveTabChangeEventFromOpenedTabs();
				}
				if (this.mDiscordClientInvokeTimer != null)
				{
					this.mDiscordClientInvokeTimer.Elapsed -= delegate(object sender, ElapsedEventArgs evt)
					{
						this.mDiscordClient.Invoke();
					};
					this.mDiscordClientInvokeTimer.Dispose();
				}
				this.disposedValue = true;
			}
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x00044E5C File Offset: 0x0004305C
		~Discord()
		{
			this.Dispose(false);
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x00009DCF File Offset: 0x00007FCF
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000793 RID: 1939
		private DiscordRpcClient mDiscordClient;

		// Token: 0x04000794 RID: 1940
		private Timer mDiscordClientInvokeTimer;

		// Token: 0x04000795 RID: 1941
		private string mPreviousAppPackage;

		// Token: 0x04000796 RID: 1942
		private List<AppSuggestionPromotion> mSystemApps = new List<AppSuggestionPromotion>();

		// Token: 0x04000797 RID: 1943
		private string mDiscordClientID = string.Empty;

		// Token: 0x04000798 RID: 1944
		private Dictionary<string, Timestamps> mAppStartTimestamp = new Dictionary<string, Timestamps>();

		// Token: 0x04000799 RID: 1945
		private MainWindow ParentWindow;

		// Token: 0x0400079A RID: 1946
		private bool mIsDiscordConnected;

		// Token: 0x0400079B RID: 1947
		private bool disposedValue;
	}
}


