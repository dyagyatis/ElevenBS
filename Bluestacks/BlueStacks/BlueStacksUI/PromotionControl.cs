using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using BlueStacks.Common;
using Newtonsoft.Json;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020001A5 RID: 421
	public partial class PromotionControl : global::System.Windows.Controls.UserControl, IDisposable
	{
		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x060010D3 RID: 4307 RVA: 0x0000C1F6 File Offset: 0x0000A3F6
		public MainWindow ParentWindow
		{
			get
			{
				if (this.mMainWindow == null)
				{
					this.mMainWindow = Window.GetWindow(this) as MainWindow;
				}
				return this.mMainWindow;
			}
		}

		// Token: 0x060010D4 RID: 4308 RVA: 0x00069B80 File Offset: 0x00067D80
		public PromotionControl()
		{
			this.InitializeComponent();
			this.PromoControl = this;
			if (!DesignerProperties.GetIsInDesignMode(this.PromoControl))
			{
				if (!string.IsNullOrEmpty(RegistryManager.Instance.PromotionId) || FeatureManager.Instance.IsPromotionFixed)
				{
					this.mPromotionImage.ImageName = Path.Combine(RegistryManager.Instance.ClientInstallDir, "Promotions/promotion.jpg");
					this.mPromotionImageGrid.Background = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 0, 0, 0));
				}
				BlueStacksUIBinding.Bind(this.BootText, "STRING_BOOT_TIME", "");
				int num = RegistryManager.Instance.LastBootTime / 400;
				if (num <= 0)
				{
					RegistryManager.Instance.LastBootTime = 120000;
					RegistryManager.Instance.NoOfBootCompleted = 0;
					num = 1000;
				}
				this.progressTimer.Tick += this.ProgressTimer_Tick;
				this.progressTimer.Interval = num;
				this.progressTimer.Start();
				if (PromotionObject.Instance == null)
				{
					PromotionObject.LoadDataFromFile();
				}
				PromotionObject.BootPromotionHandler = (EventHandler)Delegate.Combine(PromotionObject.BootPromotionHandler, new EventHandler(this.PromotionControl_BootPromotionHandler));
			}
		}

		// Token: 0x060010D5 RID: 4309 RVA: 0x0000C217 File Offset: 0x0000A417
		private void PromotionControl_BootPromotionHandler(object sender, EventArgs e)
		{
			this.PromoControl.Dispatcher.Invoke(new Action(delegate
			{
				Fraction fraction = new Fraction((long)RegistryManager.Instance.Guest[this.ParentWindow.mVmName].GuestWidth, (long)RegistryManager.Instance.Guest[this.ParentWindow.mVmName].GuestHeight);
				if (App.defaultResolution == fraction && (!this.dictRunningPromotions.Keys.All(new Func<string, bool>(PromotionObject.Instance.DictBootPromotions.Keys.Contains<string>)) || PromotionObject.Instance.DictBootPromotions.Count != this.dictRunningPromotions.Count))
				{
					this.StopSlider();
					this.StartAnimation(PromotionObject.Instance.DictBootPromotions);
				}
			}), new object[0]);
		}

		// Token: 0x060010D6 RID: 4310 RVA: 0x00069CF0 File Offset: 0x00067EF0
		private void UserControl_Loaded(object sender, RoutedEventArgs e)
		{
			Fraction fraction = new Fraction((long)RegistryManager.Instance.Guest[this.ParentWindow.mVmName].GuestWidth, (long)RegistryManager.Instance.Guest[this.ParentWindow.mVmName].GuestHeight);
			if (App.defaultResolution != fraction)
			{
				this.StartAnimation(new SerializableDictionary<string, BootPromotion>());
				return;
			}
			this.StartAnimation(PromotionObject.Instance.DictBootPromotions);
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x00069D6C File Offset: 0x00067F6C
		private void StartAnimation(SerializableDictionary<string, BootPromotion> dict)
		{
			this.PromoControl.Dispatcher.Invoke(new Action(delegate
			{
				this.dictRunningPromotions = dict.DeepCopy<SerializableDictionary<string, BootPromotion>>();
				if (dict.Count > 0)
				{
					List<KeyValuePair<string, BootPromotion>> myList = dict.ToList<KeyValuePair<string, BootPromotion>>();
					myList.Sort((KeyValuePair<string, BootPromotion> pair1, KeyValuePair<string, BootPromotion> pair2) => pair1.Value.Order.CompareTo(pair2.Value.Order));
					this.mPromotionImageGrid.Background = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 0, 0, 0));
					this.mRunPromotion = true;
					this.mSliderAnimationThread = new Thread((ThreadStart)delegate
					{
						this.mThreadId = this.mSliderAnimationThread.ManagedThreadId;
						Dictionary<BootPromotion, int> bootPromos = new Dictionary<BootPromotion, int>();
						while (this.mRunPromotion && this.mThreadId == Thread.CurrentThread.ManagedThreadId)
						{
							try
							{
								using (List<KeyValuePair<string, BootPromotion>>.Enumerator enumerator = myList.GetEnumerator())
								{
									while (enumerator.MoveNext())
									{
										KeyValuePair<string, BootPromotion> item = enumerator.Current;
										if (!this.mRunPromotion || this.mThreadId != Thread.CurrentThread.ManagedThreadId)
										{
											break;
										}
										if (this.currentBootPromotion == null)
										{
											this.currentBootPromotion = item.Value;
										}
										this.PromoControl.Dispatcher.Invoke(new Action(delegate
										{
											this.HandleAnimation(item.Value);
											this.currentBootPromotion = item.Value;
											this.SetLoadingText(item.Value.ButtonText);
											if (bootPromos.ContainsKey(item.Value))
											{
												bootPromos[item.Value] = bootPromos[item.Value] + 1;
											}
											else
											{
												bootPromos.Add(item.Value, 1);
											}
											PromotionControl.sBootPromotionDisplayed = bootPromos;
										}), new object[0]);
										this.mBootPromotionImageTimeout = PromotionObject.Instance.BootPromoDisplaytime;
										Thread.Sleep(this.mBootPromotionImageTimeout);
									}
								}
							}
							catch (Exception ex)
							{
								Logger.Error(ex.ToString());
							}
						}
					})
					{
						IsBackground = true
					};
					this.mSliderAnimationThread.Start();
				}
			}), new object[0]);
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x00069DB0 File Offset: 0x00067FB0
		private void ProgressTimer_Tick(object sender, EventArgs e)
		{
			try
			{
				this.ParentWindow.mWelcomeTab.mHomeAppManager.InitiateHtmlSidePanel();
			}
			catch (Exception ex)
			{
				Logger.Error("Exception while creating HTML sidepanel .Exception: " + ex.ToString());
			}
			if (this.mProgress >= 99.0 && !this.mForceComplete)
			{
				this.mProgressBar.Value = this.mProgress;
				this.mProgress += 0.0;
				return;
			}
			if (this.mProgress >= 95.0 && !this.mForceComplete)
			{
				this.progressTimer.Interval = this.progressTimer.Interval;
				this.mProgressBar.Value = this.mProgress;
				this.mProgress += 0.025;
				return;
			}
			this.mProgressBar.Value = this.mProgress;
			this.mProgress += 0.25;
		}

		// Token: 0x060010D9 RID: 4313 RVA: 0x00069EBC File Offset: 0x000680BC
		private void mPromoButton_Click(object sender, RoutedEventArgs e)
		{
			this.StopSlider();
			ClientStats.SendMiscellaneousStatsAsync("BootPromotion", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, JsonConvert.SerializeObject(this.currentBootPromotion.ExtraPayload), null, null, null, null, null);
			GenericAction genericAction = GenericAction.None;
			if (this.currentBootPromotion.ExtraPayload.ContainsKey("click_generic_action"))
			{
				genericAction = EnumHelper.Parse<GenericAction>(this.currentBootPromotion.ExtraPayload["click_generic_action"], GenericAction.None);
			}
			if (genericAction <= GenericAction.HomeAppTab)
			{
				if (genericAction <= GenericAction.ApplicationBrowser)
				{
					if (genericAction - GenericAction.InstallPlay <= 1)
					{
						goto IL_00C8;
					}
					if (genericAction != GenericAction.ApplicationBrowser)
					{
						goto IL_00C8;
					}
				}
				else if (genericAction != GenericAction.UserBrowser && genericAction != GenericAction.HomeAppTab)
				{
					goto IL_00C8;
				}
			}
			else if (genericAction <= GenericAction.KeyBasedPopup)
			{
				if (genericAction != GenericAction.SettingsMenu)
				{
					if (genericAction != GenericAction.KeyBasedPopup)
					{
						goto IL_00C8;
					}
					goto IL_00C8;
				}
			}
			else
			{
				if (genericAction != GenericAction.OpenSystemApp && genericAction != GenericAction.InstallPlayPopup)
				{
					goto IL_00C8;
				}
				goto IL_00C8;
			}
			this.isPerformActionOnClose = false;
			goto IL_00CF;
			IL_00C8:
			this.isPerformActionOnClose = true;
			IL_00CF:
			if (this.isPerformActionOnClose)
			{
				this.mPromotionInfoBorder.Visibility = Visibility.Visible;
				this.mPromoButton.Visibility = Visibility.Hidden;
				this.mPromoInfoText.Text = this.currentBootPromotion.PromoBtnClickStatusText.ToString(CultureInfo.InvariantCulture);
				if (string.Equals(this.currentBootPromotion.ThemeEnabled, "true", StringComparison.InvariantCultureIgnoreCase))
				{
					this.ParentWindow.Utils.ApplyTheme(this.currentBootPromotion.ThemeName);
				}
				return;
			}
			this.mExtraPayloadClicked = this.currentBootPromotion.ExtraPayload;
			this.ParentWindow.Utils.HandleGenericActionFromDictionary(this.currentBootPromotion.ExtraPayload, "boot_promo", "");
		}

		// Token: 0x060010DA RID: 4314 RVA: 0x0006A044 File Offset: 0x00068244
		private void StopSlider()
		{
			try
			{
				if (this.mRunPromotion)
				{
					this.mRunPromotion = false;
					if (PromotionControl.sBootPromotionDisplayed != null && PromotionControl.sBootPromotionDisplayed.Any<KeyValuePair<BootPromotion, int>>())
					{
						Dictionary<BootPromotion, int> bootPromos = PromotionControl.sBootPromotionDisplayed;
						PromotionControl.sBootPromotionDisplayed = null;
						ThreadPool.QueueUserWorkItem(delegate(object obj)
						{
							PromotionControl.SendPromotionStats(bootPromos);
						});
					}
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Exception aborting thread" + ex.ToString());
			}
		}

		// Token: 0x060010DB RID: 4315 RVA: 0x0006A0C4 File Offset: 0x000682C4
		private static void SendPromotionStats(Dictionary<BootPromotion, int> bootPromos)
		{
			try
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>
				{
					{
						"prod_ver",
						RegistryManager.Instance.ClientVersion
					},
					{
						"eng_ver",
						RegistryManager.Instance.Version
					},
					{
						"guid",
						RegistryManager.Instance.UserGuid
					},
					{
						"locale",
						RegistryManager.Instance.UserSelectedLocale
					},
					{
						"oem",
						RegistryManager.Instance.Oem
					},
					{
						"partner",
						RegistryManager.Instance.Partner
					},
					{
						"campaign_json",
						RegistryManager.Instance.CampaignJson
					}
				};
				List<BootBanner> list = new List<BootBanner>();
				foreach (KeyValuePair<BootPromotion, int> keyValuePair in bootPromos)
				{
					list.Add(new BootBanner
					{
						Frequency = keyValuePair.Value.ToString(CultureInfo.InvariantCulture),
						ClickActionPackagename = keyValuePair.Key.ExtraPayload["click_action_packagename"],
						ClickGenericAction = keyValuePair.Key.ExtraPayload["click_generic_action"],
						ClickActionValue = keyValuePair.Key.ExtraPayload["click_action_value"],
						Id = keyValuePair.Key.Id,
						ButtonText = keyValuePair.Key.ButtonText,
						Order = keyValuePair.Key.Order.ToString(CultureInfo.InvariantCulture),
						ImageUrl = keyValuePair.Key.ImageUrl,
						HashTags = keyValuePair.Key.ExtraPayload["hash_tags"]
					});
				}
				dictionary.Add("boot_banners", JsonConvert.SerializeObject(list));
				BstHttpClient.Post(WebHelper.GetUrlWithParams(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[]
				{
					RegistryManager.Instance.Host,
					"bs4/stats/client_boot_promotion_stats"
				})), dictionary, null, false, Strings.CurrentDefaultVmName, 0, 1, 0, false, "bgp64");
			}
			catch (Exception ex)
			{
				Logger.Error("SendPromotionStats", new object[] { ex });
			}
		}

		// Token: 0x060010DC RID: 4316 RVA: 0x0006A334 File Offset: 0x00068534
		private void SetLoadingText(string text)
		{
			if (!string.IsNullOrEmpty(text))
			{
				this.mPromoButton.Content = text;
				this.mPromoButton.Visibility = Visibility.Visible;
			}
			else
			{
				this.mPromoButton.Visibility = Visibility.Hidden;
			}
			this.isPerformActionOnClose = false;
			this.mPromotionInfoBorder.Visibility = Visibility.Collapsed;
		}

		// Token: 0x060010DD RID: 4317 RVA: 0x0000C23C File Offset: 0x0000A43C
		internal void Stop()
		{
			this.progressTimer.Stop();
			this.progressTimer.Dispose();
			this.StopSlider();
		}

		// Token: 0x060010DE RID: 4318 RVA: 0x0000C25A File Offset: 0x0000A45A
		internal void HandlePromotionEventAfterBoot()
		{
			if (this.isPerformActionOnClose)
			{
				this.ParentWindow.Utils.HandleGenericActionFromDictionary(this.currentBootPromotion.ExtraPayload, "boot_promo", "");
				this.isPerformActionOnClose = false;
			}
		}

		// Token: 0x060010DF RID: 4319 RVA: 0x0000C290 File Offset: 0x0000A490
		private void HandleAnimation(BootPromotion promo)
		{
			PromotionControl.AnimateImage(this.mPromotionImage, promo.ImagePath);
			if (!string.IsNullOrEmpty(promo.ButtonText))
			{
				this.mPromoButton.Visibility = Visibility.Visible;
				this.mPromoButton.Content = promo.ButtonText;
			}
		}

		// Token: 0x060010E0 RID: 4320 RVA: 0x0006A384 File Offset: 0x00068584
		private static void AnimateImage(CustomPictureBox image, string imagePath)
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds(0.6);
			TimeSpan timeSpan2 = TimeSpan.FromSeconds(0.6);
			DoubleAnimation fadeInAnimation = new DoubleAnimation(1.0, timeSpan);
			if (image.Source == null)
			{
				image.Opacity = 1.0;
				image.IsFullImagePath = true;
				image.ImageName = imagePath;
				return;
			}
			if (image.ImageName != imagePath)
			{
				DoubleAnimation doubleAnimation = new DoubleAnimation(0.0, timeSpan2);
				doubleAnimation.Completed += delegate(object o, EventArgs e)
				{
					image.IsFullImagePath = true;
					image.ImageName = imagePath;
					image.BeginAnimation(UIElement.OpacityProperty, fadeInAnimation);
				};
				image.BeginAnimation(UIElement.OpacityProperty, doubleAnimation);
			}
		}

		// Token: 0x060010E1 RID: 4321 RVA: 0x0000C2CD File Offset: 0x0000A4CD
		private void CloseButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.mPromotionInfoBorder.Visibility = Visibility.Collapsed;
		}

		// Token: 0x060010E2 RID: 4322 RVA: 0x0000C2DB File Offset: 0x0000A4DB
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
				if (this.progressTimer != null)
				{
					this.progressTimer.Tick -= this.ProgressTimer_Tick;
					this.progressTimer.Dispose();
				}
				this.disposedValue = true;
			}
		}

		// Token: 0x060010E3 RID: 4323 RVA: 0x0006A46C File Offset: 0x0006866C
		~PromotionControl()
		{
			this.Dispose(false);
		}

		// Token: 0x060010E4 RID: 4324 RVA: 0x0000C318 File Offset: 0x0000A518
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000AD0 RID: 2768
		private bool isPerformActionOnClose;

		// Token: 0x04000AD1 RID: 2769
		private bool mRunPromotion = true;

		// Token: 0x04000AD2 RID: 2770
		private double mProgress = 0.1;

		// Token: 0x04000AD3 RID: 2771
		private global::System.Windows.Forms.Timer progressTimer = new global::System.Windows.Forms.Timer();

		// Token: 0x04000AD4 RID: 2772
		private bool mForceComplete;

		// Token: 0x04000AD5 RID: 2773
		internal string mActionValue;

		// Token: 0x04000AD6 RID: 2774
		internal string mTextOnActionBtn;

		// Token: 0x04000AD7 RID: 2775
		internal bool mIsActionButtonToShow;

		// Token: 0x04000AD8 RID: 2776
		internal PromotionControl PromoControl;

		// Token: 0x04000AD9 RID: 2777
		private int mBootPromotionImageTimeout = 4000;

		// Token: 0x04000ADA RID: 2778
		internal BootPromotion currentBootPromotion;

		// Token: 0x04000ADB RID: 2779
		private Thread mSliderAnimationThread;

		// Token: 0x04000ADC RID: 2780
		private int mThreadId;

		// Token: 0x04000ADD RID: 2781
		private SerializableDictionary<string, BootPromotion> dictRunningPromotions = new SerializableDictionary<string, BootPromotion>();

		// Token: 0x04000ADE RID: 2782
		internal static Dictionary<BootPromotion, int> sBootPromotionDisplayed;

		// Token: 0x04000ADF RID: 2783
		private MainWindow mMainWindow;

		// Token: 0x04000AE0 RID: 2784
		internal SerializableDictionary<string, string> mExtraPayloadClicked = new SerializableDictionary<string, string>();

		// Token: 0x04000AE1 RID: 2785
		private bool disposedValue;
	}
}


