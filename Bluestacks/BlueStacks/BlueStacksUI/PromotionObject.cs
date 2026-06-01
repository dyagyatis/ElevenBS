using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x0200019F RID: 415
	public class PromotionObject
	{
		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06001029 RID: 4137 RVA: 0x00069334 File Offset: 0x00067534
		// (remove) Token: 0x0600102A RID: 4138 RVA: 0x00069368 File Offset: 0x00067568
		private static event EventHandler mBootPromotionHandler;

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x0600102B RID: 4139 RVA: 0x0000BBD6 File Offset: 0x00009DD6
		// (set) Token: 0x0600102C RID: 4140 RVA: 0x0000BBDD File Offset: 0x00009DDD
		internal static EventHandler BootPromotionHandler
		{
			get
			{
				return PromotionObject.mBootPromotionHandler;
			}
			set
			{
				PromotionObject.mBootPromotionHandler = value;
			}
		}

		// Token: 0x0600102D RID: 4141 RVA: 0x0006939C File Offset: 0x0006759C
		internal void SetDefaultMoreAppsOrder(bool overwrite = true)
		{
			if (this.MoreAppsDockOrder.Count == 0 || overwrite)
			{
				this.MoreAppsDockOrder.ClearAddRange(new SerializableDictionary<string, int>
				{
					{ "com.android.chrome", 2 },
					{ "com.android.camera2", 2 },
					{ "com.bluestacks.settings", 3 },
					{ "com.bluestacks.filemanager", 4 },
					{ "instance_manager", 5 },
					{ "help_center", 6 }
				});
			}
		}

		// Token: 0x0600102E RID: 4142 RVA: 0x0000BBE5 File Offset: 0x00009DE5
		internal void SetDefaultDockOrder(bool overwrite = true)
		{
			if (this.DockOrder.Count == 0 || overwrite)
			{
				this.DockOrder.ClearAddRange(new SerializableDictionary<string, int>
				{
					{ "appcenter", 1 },
					{ "pikaworld", 2 }
				});
			}
		}

		// Token: 0x0600102F RID: 4143 RVA: 0x0000BC21 File Offset: 0x00009E21
		internal void SetDefaultMyAppsOrder(bool overwrite = true)
		{
			if (this.MyAppsOrder.Count == 0 || overwrite)
			{
				this.MyAppsOrder.ClearAddRange(new SerializableDictionary<string, int> { { "com.android.vending", 1 } });
			}
		}

		// Token: 0x06001030 RID: 4144 RVA: 0x0000BC51 File Offset: 0x00009E51
		internal void SetDefaultOrder(bool overwrite = true)
		{
			this.SetDefaultMyAppsOrder(overwrite);
			this.SetDefaultDockOrder(overwrite);
			this.SetDefaultMoreAppsOrder(overwrite);
		}

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06001031 RID: 4145 RVA: 0x00069414 File Offset: 0x00067614
		// (remove) Token: 0x06001032 RID: 4146 RVA: 0x00069448 File Offset: 0x00067648
		private static event EventHandler mBackgroundPromotionHandler;

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x06001033 RID: 4147 RVA: 0x0000BC68 File Offset: 0x00009E68
		// (set) Token: 0x06001034 RID: 4148 RVA: 0x0000BC6F File Offset: 0x00009E6F
		internal static EventHandler BackgroundPromotionHandler
		{
			get
			{
				return PromotionObject.mBackgroundPromotionHandler;
			}
			set
			{
				PromotionObject.mBackgroundPromotionHandler = value;
				if (!PromotionObject.mIsPromotionLoading)
				{
					PromotionObject.mBackgroundPromotionHandler(PromotionObject.Instance, new EventArgs());
				}
			}
		}

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x06001035 RID: 4149 RVA: 0x0006947C File Offset: 0x0006767C
		// (remove) Token: 0x06001036 RID: 4150 RVA: 0x000694B0 File Offset: 0x000676B0
		private static event EventHandler mPromotionHandler;

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06001037 RID: 4151 RVA: 0x0000BC92 File Offset: 0x00009E92
		// (set) Token: 0x06001038 RID: 4152 RVA: 0x0000BC99 File Offset: 0x00009E99
		internal static EventHandler PromotionHandler
		{
			get
			{
				return PromotionObject.mPromotionHandler;
			}
			set
			{
				PromotionObject.mPromotionHandler = value;
				if (!PromotionObject.mIsPromotionLoading)
				{
					PromotionObject.mPromotionHandler(PromotionObject.Instance, new EventArgs());
				}
			}
		}

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x06001039 RID: 4153 RVA: 0x000694E4 File Offset: 0x000676E4
		// (remove) Token: 0x0600103A RID: 4154 RVA: 0x00069518 File Offset: 0x00067718
		private static event EventHandler mAppSpecificRulesHandler;

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x0600103B RID: 4155 RVA: 0x0000BCBC File Offset: 0x00009EBC
		// (set) Token: 0x0600103C RID: 4156 RVA: 0x0000BCC3 File Offset: 0x00009EC3
		internal static EventHandler AppSpecificRulesHandler
		{
			get
			{
				return PromotionObject.mAppSpecificRulesHandler;
			}
			set
			{
				PromotionObject.mAppSpecificRulesHandler = value;
				if (!PromotionObject.mIsPromotionLoading)
				{
					PromotionObject.mAppSpecificRulesHandler(PromotionObject.Instance, new EventArgs());
				}
			}
		}

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x0600103D RID: 4157 RVA: 0x0006954C File Offset: 0x0006774C
		// (remove) Token: 0x0600103E RID: 4158 RVA: 0x00069580 File Offset: 0x00067780
		private static event Action<bool> mAppSuggestionHandler;

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x0600103F RID: 4159 RVA: 0x0000BCE6 File Offset: 0x00009EE6
		// (set) Token: 0x06001040 RID: 4160 RVA: 0x0000BCED File Offset: 0x00009EED
		internal static Action<bool> AppSuggestionHandler
		{
			get
			{
				return PromotionObject.mAppSuggestionHandler;
			}
			set
			{
				PromotionObject.mAppSuggestionHandler = value;
			}
		}

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06001041 RID: 4161 RVA: 0x000695B4 File Offset: 0x000677B4
		// (remove) Token: 0x06001042 RID: 4162 RVA: 0x000695E8 File Offset: 0x000677E8
		private static event Action<bool> mAppRecommendationHandler;

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06001043 RID: 4163 RVA: 0x0000BCF5 File Offset: 0x00009EF5
		// (set) Token: 0x06001044 RID: 4164 RVA: 0x0000BCFC File Offset: 0x00009EFC
		internal static Action<bool> AppRecommendationHandler
		{
			get
			{
				return PromotionObject.mAppRecommendationHandler;
			}
			set
			{
				PromotionObject.mAppRecommendationHandler = value;
			}
		}

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x06001045 RID: 4165 RVA: 0x0006961C File Offset: 0x0006781C
		// (remove) Token: 0x06001046 RID: 4166 RVA: 0x00069650 File Offset: 0x00067850
		private static event Action mQuestHandler;

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06001047 RID: 4167 RVA: 0x0000BD04 File Offset: 0x00009F04
		// (set) Token: 0x06001048 RID: 4168 RVA: 0x0000BD0B File Offset: 0x00009F0B
		internal static Action QuestHandler
		{
			get
			{
				return PromotionObject.mQuestHandler;
			}
			set
			{
				PromotionObject.mQuestHandler = value;
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06001049 RID: 4169 RVA: 0x0000BD13 File Offset: 0x00009F13
		private static string FilePath
		{
			get
			{
				return Path.Combine(RegistryStrings.PromotionDirectory, "bst_promotion");
			}
		}

		// Token: 0x0600104A RID: 4170 RVA: 0x00069684 File Offset: 0x00067884
		internal static void LoadDataFromFile()
		{
			try
			{
				if (File.Exists(PromotionObject.FilePath))
				{
					using (XmlReader xmlReader = XmlReader.Create(PromotionObject.FilePath, new XmlReaderSettings
					{
						ProhibitDtd = true
					}))
					{
						Logger.Info("vikramTest: Loading PromotionObject Settings from " + PromotionObject.FilePath);
						PromotionObject.Instance = (PromotionObject)new XmlSerializer(typeof(PromotionObject)).Deserialize(xmlReader);
						Logger.Info("vikramTest: Done loading promotionObject.");
						PromotionObject.Instance.QuestHdPlayerRules.ClearSync<string, long>();
						PromotionObject.Instance.QuestRules.ClearSync<QuestRule>();
						PromotionObject.Instance.ResetQuestRules.ClearSync<string, long[]>();
					}
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Error Loading PromotionObject Settings " + ex.ToString());
			}
			finally
			{
				if (PromotionObject.Instance == null)
				{
					PromotionObject.Instance = new PromotionObject();
				}
				if (PromotionObject.Instance.DockOrder.Count == 0)
				{
					PromotionObject.Instance.SetDefaultDockOrder(true);
				}
				PromotionObject.CacheOldBootPromotions();
			}
		}

		// Token: 0x0600104B RID: 4171 RVA: 0x0000BD24 File Offset: 0x00009F24
		private static void CacheOldBootPromotions()
		{
			PromotionObject.Instance.DictOldBootPromotions.ClearAddRange(PromotionObject.Instance.DictBootPromotions);
		}

		// Token: 0x0600104C RID: 4172 RVA: 0x000697A4 File Offset: 0x000679A4
		internal static void Save()
		{
			try
			{
				if (!Directory.Exists(Directory.GetParent(PromotionObject.FilePath).FullName))
				{
					Directory.CreateDirectory(Directory.GetParent(PromotionObject.FilePath).FullName);
				}
				using (XmlTextWriter xmlTextWriter = new XmlTextWriter(PromotionObject.FilePath, Encoding.UTF8)
				{
					Formatting = Formatting.Indented
				})
				{
					new XmlSerializer(typeof(PromotionObject)).Serialize(xmlTextWriter, PromotionObject.Instance);
					xmlTextWriter.Flush();
				}
			}
			catch (Exception ex)
			{
				Logger.Error(ex.ToString());
			}
		}

		// Token: 0x0600104D RID: 4173 RVA: 0x0006984C File Offset: 0x00067A4C
		internal void PromotionLoaded()
		{
			PromotionObject.mIsPromotionLoading = false;
			EventHandler eventHandler = PromotionObject.mBootPromotionHandler;
			if (eventHandler != null)
			{
				eventHandler(this, new EventArgs());
			}
			EventHandler eventHandler2 = PromotionObject.mBackgroundPromotionHandler;
			if (eventHandler2 != null)
			{
				eventHandler2(this, new EventArgs());
			}
			Action action = PromotionObject.mQuestHandler;
			if (action != null)
			{
				action();
			}
			Action<bool> action2 = PromotionObject.mAppSuggestionHandler;
			if (action2 != null)
			{
				action2(true);
			}
			Action<bool> action3 = PromotionObject.mAppRecommendationHandler;
			if (action3 != null)
			{
				action3(true);
			}
			EventHandler eventHandler3 = PromotionObject.mPromotionHandler;
			if (eventHandler3 != null)
			{
				eventHandler3(this, new EventArgs());
			}
			EventHandler eventHandler4 = PromotionObject.mAppSpecificRulesHandler;
			if (eventHandler4 == null)
			{
				return;
			}
			eventHandler4(this, new EventArgs());
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x0600104E RID: 4174 RVA: 0x0000BD3F File Offset: 0x00009F3F
		[XmlIgnore]
		public List<string> AppSpecificRulesList { get; } = new List<string>();

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x0600104F RID: 4175 RVA: 0x0000BD47 File Offset: 0x00009F47
		public List<string> CustomCursorExcludedAppsList { get; } = new List<string> { "com.android.vending" };

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06001050 RID: 4176 RVA: 0x0000BD4F File Offset: 0x00009F4F
		// (set) Token: 0x06001051 RID: 4177 RVA: 0x0000BD57 File Offset: 0x00009F57
		[XmlIgnore]
		public bool IsRootAccessEnabled { get; set; }

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06001052 RID: 4178 RVA: 0x0000BD60 File Offset: 0x00009F60
		// (set) Token: 0x06001053 RID: 4179 RVA: 0x0000BD68 File Offset: 0x00009F68
		public string MyAppsPromotionID { get; set; } = string.Empty;

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06001054 RID: 4180 RVA: 0x0000BD71 File Offset: 0x00009F71
		// (set) Token: 0x06001055 RID: 4181 RVA: 0x0000BD79 File Offset: 0x00009F79
		public string MyAppsCrossPromotionID { get; set; } = string.Empty;

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06001056 RID: 4182 RVA: 0x0000BD82 File Offset: 0x00009F82
		// (set) Token: 0x06001057 RID: 4183 RVA: 0x0000BD8A File Offset: 0x00009F8A
		public string BackgroundPromotionID { get; set; } = string.Empty;

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06001058 RID: 4184 RVA: 0x0000BD93 File Offset: 0x00009F93
		// (set) Token: 0x06001059 RID: 4185 RVA: 0x0000BD9B File Offset: 0x00009F9B
		public string BackgroundPromotionImagePath { get; set; } = string.Empty;

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x0600105A RID: 4186 RVA: 0x0000BDA4 File Offset: 0x00009FA4
		// (set) Token: 0x0600105B RID: 4187 RVA: 0x0000BDAC File Offset: 0x00009FAC
		public SerializableDictionary<string, AppIconPromotionObject> DictAppsPromotions { get; set; } = new SerializableDictionary<string, AppIconPromotionObject>();

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x0600105C RID: 4188 RVA: 0x0000BDB5 File Offset: 0x00009FB5
		// (set) Token: 0x0600105D RID: 4189 RVA: 0x0000BDBD File Offset: 0x00009FBD
		public string QuestName { get; set; }

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x0600105E RID: 4190 RVA: 0x0000BDC6 File Offset: 0x00009FC6
		// (set) Token: 0x0600105F RID: 4191 RVA: 0x0000BDCE File Offset: 0x00009FCE
		public string QuestActionType { get; set; }

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06001060 RID: 4192 RVA: 0x0000BDD7 File Offset: 0x00009FD7
		public List<QuestRule> QuestRules { get; } = new List<QuestRule>();

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06001061 RID: 4193 RVA: 0x0000BDDF File Offset: 0x00009FDF
		// (set) Token: 0x06001062 RID: 4194 RVA: 0x0000BDE7 File Offset: 0x00009FE7
		public SerializableDictionary<string, long[]> ResetQuestRules { get; set; } = new SerializableDictionary<string, long[]>();

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06001063 RID: 4195 RVA: 0x0000BDF0 File Offset: 0x00009FF0
		// (set) Token: 0x06001064 RID: 4196 RVA: 0x0000BDF8 File Offset: 0x00009FF8
		public SerializableDictionary<string, long> QuestHdPlayerRules { get; set; } = new SerializableDictionary<string, long>();

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06001065 RID: 4197 RVA: 0x0000BE01 File Offset: 0x0000A001
		// (set) Token: 0x06001066 RID: 4198 RVA: 0x0000BE09 File Offset: 0x0000A009
		public SerializableDictionary<string, int> MyAppsOrder { get; set; } = new SerializableDictionary<string, int>();

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06001067 RID: 4199 RVA: 0x0000BE12 File Offset: 0x0000A012
		// (set) Token: 0x06001068 RID: 4200 RVA: 0x0000BE1A File Offset: 0x0000A01A
		public SerializableDictionary<string, int> DockOrder { get; set; } = new SerializableDictionary<string, int>
		{
			{ "appcenter", 1 },
			{ "com.android.vending", 2 },
			{ "pikaworld", 3 },
			{ "macro_recorder", 4 },
			{ "instance_manager", 5 },
			{ "help_center", 6 }
		};

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06001069 RID: 4201 RVA: 0x0000BE23 File Offset: 0x0000A023
		// (set) Token: 0x0600106A RID: 4202 RVA: 0x0000BE2B File Offset: 0x0000A02B
		public SerializableDictionary<string, int> MoreAppsDockOrder { get; set; } = new SerializableDictionary<string, int>
		{
			{ "appcenter", 1 },
			{ "com.android.vending", 2 },
			{ "pikaworld", 3 },
			{ "macro_recorder", 4 },
			{ "instance_manager", 5 },
			{ "help_center", 6 }
		};

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x0600106B RID: 4203 RVA: 0x0000BE34 File Offset: 0x0000A034
		// (set) Token: 0x0600106C RID: 4204 RVA: 0x0000BE3C File Offset: 0x0000A03C
		internal SerializableDictionary<string, BootPromotion> DictOldBootPromotions { get; set; } = new SerializableDictionary<string, BootPromotion>();

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x0600106D RID: 4205 RVA: 0x0000BE45 File Offset: 0x0000A045
		// (set) Token: 0x0600106E RID: 4206 RVA: 0x0000BE4D File Offset: 0x0000A04D
		public int BootPromoDisplaytime { get; set; } = 4000;

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x0600106F RID: 4207 RVA: 0x0000BE56 File Offset: 0x0000A056
		// (set) Token: 0x06001070 RID: 4208 RVA: 0x0000BE5E File Offset: 0x0000A05E
		public SerializableDictionary<string, BootPromotion> DictBootPromotions { get; set; } = new SerializableDictionary<string, BootPromotion>();

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06001071 RID: 4209 RVA: 0x0000BE67 File Offset: 0x0000A067
		// (set) Token: 0x06001072 RID: 4210 RVA: 0x0000BE6F File Offset: 0x0000A06F
		public SerializableDictionary<string, SearchRecommendation> SearchRecommendations { get; set; } = new SerializableDictionary<string, SearchRecommendation>();

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06001073 RID: 4211 RVA: 0x0000BE78 File Offset: 0x0000A078
		// (set) Token: 0x06001074 RID: 4212 RVA: 0x0000BE80 File Offset: 0x0000A080
		public AppRecommendationSection AppRecommendations { get; set; } = new AppRecommendationSection();

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06001075 RID: 4213 RVA: 0x0000BE89 File Offset: 0x0000A089
		public List<AppSuggestionPromotion> AppSuggestionList { get; } = new List<AppSuggestionPromotion>();

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06001076 RID: 4214 RVA: 0x0000BE91 File Offset: 0x0000A091
		public List<string> BlackListedApplicationsList { get; } = new List<string>();

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06001077 RID: 4215 RVA: 0x0000BE99 File Offset: 0x0000A099
		// (set) Token: 0x06001078 RID: 4216 RVA: 0x0000BEA1 File Offset: 0x0000A0A1
		public SerializableDictionary<string, string> StartupTab { get; set; } = new SerializableDictionary<string, string>();

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06001079 RID: 4217 RVA: 0x0000BEAA File Offset: 0x0000A0AA
		// (set) Token: 0x0600107A RID: 4218 RVA: 0x0000BEB2 File Offset: 0x0000A0B2
		public bool IsShowOtsFeedback { get; set; }

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x0600107B RID: 4219 RVA: 0x0000BEBB File Offset: 0x0000A0BB
		// (set) Token: 0x0600107C RID: 4220 RVA: 0x0000BEC3 File Offset: 0x0000A0C3
		public string DiscordClientID { get; set; }

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x0600107D RID: 4221 RVA: 0x0000BECC File Offset: 0x0000A0CC
		// (set) Token: 0x0600107E RID: 4222 RVA: 0x0000BED4 File Offset: 0x0000A0D4
		public bool IsSecurityMetricsEnable { get; set; }

		// Token: 0x04000A7F RID: 2687
		private static bool mIsPromotionLoading = true;

		// Token: 0x04000A80 RID: 2688
		internal static volatile bool mIsBootPromotionLoading = true;

		// Token: 0x04000A88 RID: 2696
		private const string sPromotionFilename = "bst_promotion";

		// Token: 0x04000A89 RID: 2697
		internal static PromotionObject Instance = null;
	}
}
