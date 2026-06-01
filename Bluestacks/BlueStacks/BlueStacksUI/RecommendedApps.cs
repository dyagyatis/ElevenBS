using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using BlueStacks.Common;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x0200010E RID: 270
	public partial class RecommendedApps : UserControl
	{
		// Token: 0x06000B5C RID: 2908 RVA: 0x000093E0 File Offset: 0x000075E0
		public RecommendedApps()
		{
			this.InitializeComponent();
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000B5D RID: 2909 RVA: 0x000093EE File Offset: 0x000075EE
		// (set) Token: 0x06000B5E RID: 2910 RVA: 0x000093F6 File Offset: 0x000075F6
		internal AppRecommendation AppRecomendation { get; set; }

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000B5F RID: 2911 RVA: 0x000093FF File Offset: 0x000075FF
		// (set) Token: 0x06000B60 RID: 2912 RVA: 0x00009407 File Offset: 0x00007607
		internal int RecommendedAppPosition { get; set; }

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000B61 RID: 2913 RVA: 0x00009410 File Offset: 0x00007610
		// (set) Token: 0x06000B62 RID: 2914 RVA: 0x00009418 File Offset: 0x00007618
		internal int RecommendedAppRank { get; set; }

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000B63 RID: 2915 RVA: 0x00009421 File Offset: 0x00007621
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

		// Token: 0x06000B64 RID: 2916 RVA: 0x0003F584 File Offset: 0x0003D784
		internal void Populate(AppRecommendation recom, int appPosition, int appRank)
		{
			this.AppRecomendation = recom;
			this.recomIcon.IsFullImagePath = true;
			this.recomIcon.ImageName = recom.ImagePath;
			this.appNameTextBlock.Text = recom.ExtraPayload["click_action_title"];
			this.appGenreTextBlock.Text = recom.GameGenre;
			this.RecommendedAppPosition = appPosition;
			this.RecommendedAppRank = appRank;
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x0003F5F0 File Offset: 0x0003D7F0
		private void Recommendation_Click(object sender, MouseButtonEventArgs e)
		{
			try
			{
				JArray jarray = new JArray();
				JObject jobject = new JObject
				{
					{
						"app_loc",
						(this.AppRecomendation.ExtraPayload["click_generic_action"] == "InstallCDN") ? "cdn" : "gplay"
					},
					{
						"app_pkg",
						this.AppRecomendation.ExtraPayload["click_action_packagename"]
					},
					{
						"is_installed",
						this.ParentWindow.mAppHandler.IsAppInstalled(this.AppRecomendation.ExtraPayload["click_action_packagename"]) ? "true" : "false"
					},
					{
						"app_position",
						this.RecommendedAppPosition.ToString(CultureInfo.InvariantCulture)
					},
					{
						"app_rank",
						this.RecommendedAppRank.ToString(CultureInfo.InvariantCulture)
					}
				};
				jarray.Add(jobject);
				ClientStats.SendFrontendClickStats("apps_recommendation", "click", null, this.AppRecomendation.ExtraPayload["click_action_packagename"], null, null, null, jarray.ToString(Formatting.None, new JsonConverter[0]));
			}
			catch (Exception ex)
			{
				Logger.Error("Exception while sending stats to cloud for apps_recommendation_click " + ex.ToString());
			}
			this.ParentWindow.Utils.HandleGenericActionFromDictionary(this.AppRecomendation.ExtraPayload, "search_suggestion", "");
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x00009442 File Offset: 0x00007642
		private void UserControl_MouseEnter(object sender, MouseEventArgs e)
		{
			BlueStacksUIBinding.BindColor(this.mMainGrid, Control.BackgroundProperty, "SearchGridBackgroundHoverColor");
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x00009459 File Offset: 0x00007659
		private void UserControl_MouseLeave(object sender, MouseEventArgs e)
		{
			this.mMainGrid.Background = Brushes.Transparent;
		}

		// Token: 0x040006E5 RID: 1765
		private MainWindow mMainWindow;
	}
}
