using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x0200010F RID: 271
	public partial class RecommendedAppsSection : UserControl
	{
		// Token: 0x06000B6A RID: 2922 RVA: 0x0000946B File Offset: 0x0000766B
		public RecommendedAppsSection(string header)
		{
			this.InitializeComponent();
			this.mSectionHeader.Text = header;
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x0003F878 File Offset: 0x0003DA78
		internal void AddSuggestedApps(MainWindow ParentWindow, List<AppRecommendation> suggestedApps, int clientShowCount)
		{
			int num = 1;
			int num2 = 1;
			ParentWindow.mWelcomeTab.mHomeAppManager.ClearAppRecommendationPool();
			foreach (AppRecommendation appRecommendation in suggestedApps)
			{
				if (!ParentWindow.mAppHandler.IsAppInstalled(appRecommendation.ExtraPayload["click_action_packagename"]))
				{
					RecommendedApps recommendedApps = new RecommendedApps();
					recommendedApps.Populate(appRecommendation, num, num2);
					if (num <= clientShowCount)
					{
						this.mAppRecommendationsPanel.Children.Add(recommendedApps);
						num++;
					}
					else
					{
						ParentWindow.mWelcomeTab.mHomeAppManager.AddToAppRecommendationPool(recommendedApps);
					}
				}
				num2++;
			}
		}
	}
}
