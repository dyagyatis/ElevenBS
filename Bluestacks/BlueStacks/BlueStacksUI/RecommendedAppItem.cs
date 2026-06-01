using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x0200010D RID: 269
	public partial class RecommendedAppItem : UserControl
	{
		// Token: 0x06000B52 RID: 2898 RVA: 0x0000938E File Offset: 0x0000758E
		public RecommendedAppItem()
		{
			this.InitializeComponent();
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000B53 RID: 2899 RVA: 0x0000939C File Offset: 0x0000759C
		// (set) Token: 0x06000B54 RID: 2900 RVA: 0x000093A4 File Offset: 0x000075A4
		internal SearchRecommendation SearchRecomendation { get; set; }

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000B55 RID: 2901 RVA: 0x000093AD File Offset: 0x000075AD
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

		// Token: 0x06000B56 RID: 2902 RVA: 0x0003F308 File Offset: 0x0003D508
		internal void Populate(MainWindow parentWindow, SearchRecommendation recom)
		{
			this.mMainWindow = parentWindow;
			this.recomIcon.IsFullImagePath = true;
			this.recomIcon.ImageName = recom.ImagePath;
			this.installButton.ButtonColor = ButtonColors.Green;
			this.installButton.Content = (this.ParentWindow.mAppHandler.IsAppInstalled(recom.ExtraPayload["click_action_packagename"]) ? LocaleStrings.GetLocalizedString("STRING_PLAY", "") : LocaleStrings.GetLocalizedString("STRING_INSTALL", ""));
			this.appNameTextBlock.Text = recom.ExtraPayload["click_action_title"];
			this.SearchRecomendation = recom;
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x0003F3B8 File Offset: 0x0003D5B8
		private void Recommendation_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				ClientStats.SendFrontendClickStats("search_suggestion_click", "", (this.SearchRecomendation.ExtraPayload["click_generic_action"] == "InstallCDN") ? "cdn" : "gplay", this.SearchRecomendation.ExtraPayload["click_action_packagename"], this.ParentWindow.mAppHandler.IsAppInstalled(this.SearchRecomendation.ExtraPayload["click_action_packagename"]) ? "true" : "false", null, null, null);
			}
			catch (Exception ex)
			{
				Logger.Error("Exception while sending stats to cloud for search_suggestion_click " + ex.ToString());
			}
			this.ParentWindow.Utils.HandleGenericActionFromDictionary(this.SearchRecomendation.ExtraPayload, "search_suggestion", "");
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x000093CE File Offset: 0x000075CE
		private void UserControl_MouseEnter(object sender, MouseEventArgs e)
		{
			BlueStacksUIBinding.BindColor(this, Control.BackgroundProperty, "SearchGridBackgroundHoverColor");
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x00008588 File Offset: 0x00006788
		private void UserControl_MouseLeave(object sender, MouseEventArgs e)
		{
			base.Background = Brushes.Transparent;
		}

		// Token: 0x040006DD RID: 1757
		private MainWindow mMainWindow;
	}
}
