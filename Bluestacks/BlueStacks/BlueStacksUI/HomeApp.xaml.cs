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
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using BlueStacks.Common;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BlueStacks.BlueStacksUI
{
    // Класс должен быть partial, чтобы объединиться с кодом из XAML
    public partial class HomeApp : UserControl
    {
        // Логические поля (их нет в XAML, поэтому оставляем здесь)
        private MainWindow mMainWindow;
        private SidePanelVisibility? mCurrentSidePanelVisibility;
        private bool mIsSidePanelContentLoadedOnce;
        internal List<RecommendedApps> sAppRecommendationsPool = new List<RecommendedApps>();
        private DispatcherTimer searchHoverTimer;
        private string defaultSearchBoxText = LocaleStrings.GetLocalizedString("STRING_SEARCH", "");
        private bool mIsShowSearchRecommendations;
        private static object syncRoot = new object();
        private AppIconUI moreAppsIcon;
        private WrapPanel InstalledAppsDrawer;

        // Свойство для BrowserControl
        internal bool SideHtmlBrowserInited { get; set; }
        internal BrowserControl SideHtmlBrowser { get; set; }

        private MainWindow ParentWindow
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

        public HomeApp(MainWindow window)
        {
            // ЭТО САМАЯ ВАЖНАЯ СТРОКА. Она загружает XAML.
            // Если её нет - будет черный экран.
            // Метод определен в скрытом файле .g.i.cs, писать его вручную НЕ НАДО.
            this.InitializeComponent();

            this.mMainWindow = window;
            this.SetWallpaper();

            // Связываем элементы после InitializeComponent
            if (this.InstalledAppsDrawerScrollBar != null)
            {
                this.InstalledAppsDrawer = this.InstalledAppsDrawerScrollBar.Content as WrapPanel;
            }

            if (this.mLoadingGrid != null)
                this.mLoadingGrid.ProgressText = "STRING_LOADING_ENGINE";

            if (!DesignerProperties.GetIsInDesignMode(this) && PromotionObject.Instance != null)
            {
                PromotionObject.BackgroundPromotionHandler = (EventHandler)Delegate.Combine(PromotionObject.BackgroundPromotionHandler, new EventHandler(this.HomeApp_BackgroundPromotionHandler));
            }

            if (!FeatureManager.Instance.IsMultiInstanceControlsGridVisible && this.mMultiInstanceControlsGrid != null)
            {
                this.mMultiInstanceControlsGrid.Visibility = Visibility.Hidden;
            }

            if (!FeatureManager.Instance.IsAppSettingsAvailable)
            {
                if (this.mAppSettings != null) this.mAppSettings.Visibility = Visibility.Hidden;
                if (this.mGridSeparator != null) this.mGridSeparator.Visibility = Visibility.Hidden;
            }

            this.searchHoverTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(700.0)
            };
            this.searchHoverTimer.Tick += delegate
            {
                this.OpenSearchSuggestions();
            };

            if (this.Mask != null && this.searchTextBoxBorder != null)
            {
                this.Mask.CornerRadius = new CornerRadius(0.0, this.searchTextBoxBorder.CornerRadius.TopRight, this.searchTextBoxBorder.CornerRadius.BottomRight, 0.0);
            }

            this.GetSearchTextFromCloud();
        }

        internal void AddDockPanelIcon(AppIconModel icon, DownloadInstallApk downloadInstallApk = null)
        {
            if (this.mDockPanel == null) return;

            int num = 0;
            using (IEnumerator<AppIconUI> enumerator = this.mDockPanel.Children.OfType<AppIconUI>().GetEnumerator())
            {
                while (enumerator.MoveNext() && enumerator.Current.mAppIconModel.MyAppPriority <= icon.MyAppPriority)
                {
                    num++;
                }
            }
            AppIconUI newAppIconUI = this.GetNewAppIconUI(icon, downloadInstallApk);
            this.mDockPanel.Children.Insert(num, newAppIconUI);
            if (this.moreAppsIcon != null && this.mDockPanel.Children.Contains(this.moreAppsIcon))
            {
                this.mDockPanel.Children.Remove(this.moreAppsIcon);
                this.mDockPanel.Children.Add(this.moreAppsIcon);
            }
        }

        internal void AddMoreAppsDockPanelIcon(AppIconModel icon, DownloadInstallApk downloadInstallApk = null)
        {
            if (this.mMoreAppsDockPanel == null) return;

            int num = 0;
            using (IEnumerator<AppIconUI> enumerator = this.mMoreAppsDockPanel.Children.OfType<AppIconUI>().GetEnumerator())
            {
                while (enumerator.MoveNext() && enumerator.Current.mAppIconModel.MyAppPriority <= icon.MyAppPriority)
                {
                    num++;
                }
            }
            AppIconUI newAppIconUI = this.GetNewAppIconUI(icon, downloadInstallApk);
            this.mMoreAppsDockPanel.Children.Insert(num, newAppIconUI);
        }

        internal void AddInstallDrawerIcon(AppIconModel icon, DownloadInstallApk downloadInstallApk = null)
        {
            if (this.InstalledAppsDrawer == null) return;

            int num = 0;
            using (IEnumerator<AppIconUI> enumerator = this.InstalledAppsDrawer.Children.OfType<AppIconUI>().GetEnumerator())
            {
                while (enumerator.MoveNext() && enumerator.Current.mAppIconModel.MyAppPriority <= icon.MyAppPriority)
                {
                    num++;
                }
            }
            AppIconUI newAppIconUI = this.GetNewAppIconUI(icon, downloadInstallApk);
            this.InstalledAppsDrawer.Children.Insert(num, newAppIconUI);
        }

        internal void RemoveAppIconFromUI(AppIconModel appIcon)
        {
            if (this.InstalledAppsDrawer != null)
                this.InstalledAppsDrawer.Children.Remove((from AppIconUI s in this.InstalledAppsDrawer.Children
                                                          where s.mAppIconModel.PackageName == appIcon.PackageName
                                                          select s).FirstOrDefault<AppIconUI>());

            if (this.mDockPanel != null)
                this.mDockPanel.Children.Remove((from AppIconUI s in this.mDockPanel.Children
                                                 where s.mAppIconModel.PackageName == appIcon.PackageName
                                                 select s).FirstOrDefault<AppIconUI>());

            if (this.mMoreAppsDockPanel != null)
                this.mMoreAppsDockPanel.Children.Remove((from AppIconUI s in this.mMoreAppsDockPanel.Children
                                                         where s.mAppIconModel.PackageName == appIcon.PackageName
                                                         select s).FirstOrDefault<AppIconUI>());
        }

        internal void InitUIAppPromotionEvents()
        {
            if (PromotionObject.Instance != null)
            {
                PromotionObject.AppRecommendationHandler = (Action<bool>)Delegate.Combine(PromotionObject.AppRecommendationHandler, new Action<bool>(this.ShowAppRecommendations));
            }
        }

        private void HomeApp_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.OriginalSource == this.InstalledAppsDrawerScrollBar && this.ParentWindow != null)
            {
                this.ParentWindow.StaticComponents.ShowUninstallButtons(false);
            }
        }

        internal void InitMoreAppsIcon()
        {
            if (this.mDockPanel == null) return;

            AppIconModel appIconModel = new AppIconModel();
            appIconModel.AppName = LocaleStrings.GetLocalizedString("STRING_MORE_APPS", "");
            appIconModel.ImageName = "moreapps";
            appIconModel.AddToDock(50.0, 50.0);
            this.moreAppsIcon = new AppIconUI(this.ParentWindow, appIconModel);
            this.moreAppsIcon.Click += this.MoreAppsIcon_Click;
            this.mDockPanel.Children.Add(this.moreAppsIcon);
        }

        private void MoreAppsIcon_Click(object sender, RoutedEventArgs e)
        {
            AppIconUI appIconUI = sender as AppIconUI;
            if (this.mDockAppIconToolTipPopup != null) this.mDockAppIconToolTipPopup.IsOpen = false;
            if (this.mMoreAppsDockPopup != null)
            {
                this.mMoreAppsDockPopup.PlacementTarget = appIconUI.mAppImage;
                this.mMoreAppsDockPopup.IsOpen = true;
            }
        }

        private void Close_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (this.mMoreAppsDockPopup != null)
            {
                this.mMoreAppsDockPopup.IsOpen = false;
                this.mMoreAppsDockPopup.StaysOpen = false;
            }
        }

        private void InstalledAppsDrawerScrollBar_ScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            if (this.InstalledAppsDrawerScrollBar == null) return;

            double verticalOffset = this.InstalledAppsDrawerScrollBar.VerticalOffset;
            if (this.InstalledAppsDrawerScrollBar.ComputedVerticalScrollBarVisibility != Visibility.Visible)
            {
                this.InstalledAppsDrawerScrollBar.OpacityMask = null;
                return;
            }
            if (verticalOffset <= 1.0)
            {
                this.InstalledAppsDrawerScrollBar.OpacityMask = BluestacksUIColor.mTopOpacityMask;
                return;
            }
            if (verticalOffset == this.InstalledAppsDrawerScrollBar.ScrollableHeight)
            {
                this.InstalledAppsDrawerScrollBar.OpacityMask = BluestacksUIColor.mBottomOpacityMask;
                return;
            }
            this.InstalledAppsDrawerScrollBar.OpacityMask = BluestacksUIColor.mScrolledOpacityMask;
        }

        private void mCloseAppSuggPopup_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (this.mSuggestedAppPopUp != null)
                this.mSuggestedAppPopUp.IsOpen = false;
        }

        private AppIconUI GetNewAppIconUI(AppIconModel iconModel, DownloadInstallApk downloadInstallApk = null)
        {
            AppIconUI appIconUI = new AppIconUI(this.ParentWindow, iconModel);
            if (downloadInstallApk != null)
            {
                appIconUI.InitAppDownloader(downloadInstallApk);
            }
            return appIconUI;
        }

        internal void InitiateSideHtmlBrowser()
        {
            object obj = HomeApp.syncRoot;
            lock (obj)
            {
                if (FeatureManager.Instance.IsHtmlSideBar && !this.SideHtmlBrowserInited && CefHelper.CefInited && !RegistryManager.Instance.IsPremium)
                {
                    this.CreateSideHtmlBrowserControl();
                }
            }
        }

        private void CreateSideHtmlBrowserControl()
        {
            this.SideHtmlBrowserInited = true;
            base.Dispatcher.Invoke(new Action(delegate
            {
                if (this.mAppRecommendationsGrid == null) return;

                BrowserControl browserControl = new BrowserControl(BlueStacksUIUtils.GetHtmlSidePanelUrl())
                {
                    Visibility = Visibility.Visible
                };
                CustomPictureBox customPictureBox = new CustomPictureBox
                {
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    Height = 30.0,
                    Width = 30.0,
                    ImageName = "loader",
                    IsImageToBeRotated = true
                };
                this.mAppRecommendationsGrid.Children.Add(browserControl);
                this.mAppRecommendationsGrid.Children.Add(customPictureBox);
                browserControl.CreateNewBrowser();
                this.SideHtmlBrowser = browserControl;
            }), new object[0]);
        }

        private void ChangeSideRecommendationsVisibility(bool isAppRecommendationsVisible, bool isSearchBarVisible)
        {
            base.Dispatcher.Invoke(new Action(delegate
            {
                if (!isAppRecommendationsVisible)
                {
                    if (!isAppRecommendationsVisible)
                    {
                        if (this.mAppRecommendationsGrid != null) this.mAppRecommendationsGrid.Visibility = Visibility.Collapsed;
                        if (this.InstalledAppsDrawerScrollBar != null) this.InstalledAppsDrawerScrollBar.SetValue(Grid.ColumnSpanProperty, 2);
                        if (this.mMultiInstanceControlsGrid != null) this.mMultiInstanceControlsGrid.SetValue(Grid.ColumnSpanProperty, 2);

                        if (isSearchBarVisible)
                        {
                            if (this.mSearchGrid != null)
                            {
                                this.mSearchGrid.Visibility = Visibility.Visible;
                                this.mSearchGrid.Margin = new Thickness(0.0, 20.0, 20.0, 0.0);
                                this.mSearchGrid.Width = 350.0;
                            }
                            this.mIsShowSearchRecommendations = true;
                            if (this.mSearchRecommendationBorder != null)
                            {
                                this.mSearchRecommendationBorder.Margin = new Thickness(0.0, 59.0, 20.0, 0.0);
                                this.mSearchRecommendationBorder.Width = 350.0;
                            }
                            return;
                        }
                        if (this.mSearchGrid != null) this.mSearchGrid.Visibility = Visibility.Collapsed;
                    }
                    return;
                }

                if (this.mAppRecommendationsGrid != null) this.mAppRecommendationsGrid.Visibility = Visibility.Visible;
                if (this.InstalledAppsDrawerScrollBar != null) this.InstalledAppsDrawerScrollBar.SetValue(Grid.ColumnSpanProperty, 1);
                if (this.mMultiInstanceControlsGrid != null) this.mMultiInstanceControlsGrid.SetValue(Grid.ColumnSpanProperty, 1);

                if (isSearchBarVisible)
                {
                    if (this.mDiscoverApps != null) this.mDiscoverApps.Visibility = Visibility.Visible;
                    if (this.appRecomScrollViewer != null) this.appRecomScrollViewer.Visibility = Visibility.Visible;
                    if (this.mSearchGrid != null)
                    {
                        this.mSearchGrid.Visibility = Visibility.Visible;
                        this.mSearchGrid.Margin = new Thickness(20.0, 54.0, 20.0, 0.0);
                        this.mSearchGrid.Width = 240.0;
                    }
                    this.mIsShowSearchRecommendations = false;
                    if (this.mSearchRecommendationBorder != null)
                    {
                        this.mSearchRecommendationBorder.Margin = new Thickness(20.0, 88.0, 20.0, 0.0);
                        this.mSearchRecommendationBorder.Width = 240.0;
                    }
                    return;
                }

                if (this.mSearchGrid != null) this.mSearchGrid.Visibility = Visibility.Collapsed;
                if (this.mDiscoverApps != null) this.mDiscoverApps.Visibility = Visibility.Collapsed;
                if (this.appRecomScrollViewer != null) this.appRecomScrollViewer.Visibility = Visibility.Collapsed;
                if (this.mAppRecommendationsGrid != null) this.mAppRecommendationsGrid.Width = 345.0;
            }), new object[0]);
        }

        private void ShowAppRecommendations(bool isContentReloadRequired)
        {
            try
            {
                base.Dispatcher.Invoke(new Action(delegate
                {
                    if ((this.ParentWindow != null && this.ParentWindow.ActualWidth <= 700.0) || FeatureManager.Instance.IsCustomUIForDMMSandbox || !FeatureManager.Instance.IsSearchBarVisible || RegistryManager.Instance.InstallationType == InstallationTypes.GamingEdition)
                    {
                        if (this.mCurrentSidePanelVisibility != null)
                        {
                            SidePanelVisibility? sidePanelVisibility = this.mCurrentSidePanelVisibility;
                            SidePanelVisibility sidePanelVisibility2 = SidePanelVisibility.BothSearchBarAndSidepanelHidden;
                            if ((sidePanelVisibility.GetValueOrDefault() == sidePanelVisibility2) & (sidePanelVisibility != null))
                            {
                                return;
                            }
                        }
                        this.ChangeSideRecommendationsVisibility(false, false);
                        this.mCurrentSidePanelVisibility = new SidePanelVisibility?(SidePanelVisibility.BothSearchBarAndSidepanelHidden);
                        return;
                    }
                    if (!RegistryManager.Instance.IsPremium)
                    {
                        if (!FeatureManager.Instance.IsHtmlSideBar)
                        {
                            if (!FeatureManager.Instance.IsShowAppRecommendations)
                            {
                                goto IL_00EA;
                            }
                            AppRecommendationSection appRecommendations = PromotionObject.Instance.AppRecommendations;
                            if (appRecommendations != null && appRecommendations.AppSuggestions.Count == 0)
                            {
                                goto IL_00EA;
                            }
                        }
                        if (!FeatureManager.Instance.IsHtmlSideBar)
                        {
                            if (isContentReloadRequired || !this.mIsSidePanelContentLoadedOnce)
                            {
                                if (this.mAppRecommendationSectionsPanel != null)
                                {
                                    this.mAppRecommendationSectionsPanel.Children.Clear();
                                    AppRecommendationSection appRecommendations2 = PromotionObject.Instance.AppRecommendations;
                                    RecommendedAppsSection recommendedAppsSection = new RecommendedAppsSection(appRecommendations2.AppSuggestionHeader);
                                    recommendedAppsSection.AddSuggestedApps(this.ParentWindow, appRecommendations2.AppSuggestions, appRecommendations2.ClientShowCount);
                                    if (recommendedAppsSection.mAppRecommendationsPanel.Children.Count != 0)
                                    {
                                        this.mAppRecommendationSectionsPanel.Children.Add(recommendedAppsSection);
                                        this.mAppRecommendationSectionsPanel.Visibility = Visibility.Visible;
                                        if (this.mAppRecommendationsGenericMessages != null)
                                            this.mAppRecommendationsGenericMessages.Visibility = Visibility.Collapsed;
                                        this.SendAppRecommendationsImpressionStats();
                                    }
                                }
                                this.mIsSidePanelContentLoadedOnce = true;
                            }
                            if (this.mCurrentSidePanelVisibility != null)
                            {
                                SidePanelVisibility? sidePanelVisibility = this.mCurrentSidePanelVisibility;
                                SidePanelVisibility sidePanelVisibility2 = SidePanelVisibility.BothSearchBarAndSidepanelVisible;
                                if ((sidePanelVisibility.GetValueOrDefault() == sidePanelVisibility2) & (sidePanelVisibility != null))
                                {
                                    return;
                                }
                            }
                            this.ChangeSideRecommendationsVisibility(true, true);
                            this.mCurrentSidePanelVisibility = new SidePanelVisibility?(SidePanelVisibility.BothSearchBarAndSidepanelVisible);
                            return;
                        }
                        if (!this.SideHtmlBrowserInited)
                        {
                            this.InitiateSideHtmlBrowser();
                        }
                        if (!RegistryManager.Instance.IsPremium)
                        {
                            if (this.mCurrentSidePanelVisibility != null)
                            {
                                SidePanelVisibility? sidePanelVisibility = this.mCurrentSidePanelVisibility;
                                SidePanelVisibility sidePanelVisibility2 = SidePanelVisibility.OnlySidepanelVisible;
                                if ((sidePanelVisibility.GetValueOrDefault() == sidePanelVisibility2) & (sidePanelVisibility != null))
                                {
                                    return;
                                }
                            }
                            this.ChangeSideRecommendationsVisibility(true, false);
                            this.mCurrentSidePanelVisibility = new SidePanelVisibility?(SidePanelVisibility.OnlySidepanelVisible);
                            return;
                        }
                        return;
                    }
                IL_00EA:
                    if (this.mCurrentSidePanelVisibility != null)
                    {
                        SidePanelVisibility? sidePanelVisibility = this.mCurrentSidePanelVisibility;
                        SidePanelVisibility sidePanelVisibility2 = SidePanelVisibility.OnlySearchBarVisible;
                        if ((sidePanelVisibility.GetValueOrDefault() == sidePanelVisibility2) & (sidePanelVisibility != null))
                        {
                            return;
                        }
                    }
                    this.ChangeSideRecommendationsVisibility(false, true);
                    this.mCurrentSidePanelVisibility = new SidePanelVisibility?(SidePanelVisibility.OnlySearchBarVisible);
                }), new object[0]);
            }
            catch (Exception ex)
            {
                Logger.Warning("Exception in showing app recommendations, " + ex.ToString());
            }
        }

        internal void UpdateRecommendedAppsInstallStatus(string package)
        {
            if (this.mAppRecommendationSectionsPanel != null && this.mAppRecommendationSectionsPanel.Children.Count > 0)
            {
                int num = -1;
                RecommendedAppsSection recommendedAppsSection = this.mAppRecommendationSectionsPanel.Children[0] as RecommendedAppsSection;
                RecommendedApps recommendedApps = null;
                for (int i = 0; i < recommendedAppsSection.mAppRecommendationsPanel.Children.Count; i++)
                {
                    RecommendedApps recommendedApps2 = recommendedAppsSection.mAppRecommendationsPanel.Children[i] as RecommendedApps;
                    if (recommendedApps2.AppRecomendation.AppPackage.Equals(package, StringComparison.InvariantCultureIgnoreCase))
                    {
                        num = i;
                        recommendedApps = recommendedApps2;
                        break;
                    }
                }
                if (num != -1)
                {
                    recommendedAppsSection.mAppRecommendationsPanel.Children.RemoveAt(num);
                    if (this.sAppRecommendationsPool.Count > 0)
                    {
                        int num2 = 1;
                        for (int j = 0; j < this.sAppRecommendationsPool.Count; j++)
                        {
                            RecommendedApps recommendedApps3 = this.sAppRecommendationsPool[j];
                            if (!this.ParentWindow.mAppHandler.IsAppInstalled(recommendedApps3.AppRecomendation.ExtraPayload["click_action_packagename"]))
                            {
                                recommendedApps3.RecommendedAppPosition = recommendedApps.RecommendedAppPosition;
                                recommendedAppsSection.mAppRecommendationsPanel.Children.Insert(num, recommendedApps3);
                                JArray jarray = new JArray();
                                JObject jobject = new JObject
                                {
                                    {
                                        "app_loc",
                                        (recommendedApps3.AppRecomendation.ExtraPayload["click_generic_action"] == "InstallCDN") ? "cdn" : "gplay"
                                    },
                                    {
                                        "app_pkg",
                                        recommendedApps3.AppRecomendation.ExtraPayload["click_action_packagename"]
                                    },
                                    {
                                        "is_installed",
                                        this.ParentWindow.mAppHandler.IsAppInstalled(recommendedApps3.AppRecomendation.ExtraPayload["click_action_packagename"]) ? "true" : "false"
                                    },
                                    {
                                        "app_position",
                                        recommendedApps3.RecommendedAppPosition.ToString(CultureInfo.InvariantCulture)
                                    },
                                    {
                                        "app_rank",
                                        recommendedApps3.RecommendedAppRank.ToString(CultureInfo.InvariantCulture)
                                    }
                                };
                                jarray.Add(jobject);
                                ClientStats.SendFrontendClickStats("apps_recommendation", "impression", null, null, null, null, null, jarray.ToString(Formatting.None, new JsonConverter[0]));
                                break;
                            }
                            num2++;
                        }
                        this.sAppRecommendationsPool.RemoveRange(0, num2);
                    }
                    if (recommendedAppsSection.mAppRecommendationsPanel.Children.Count == 0)
                    {
                        this.mAppRecommendationSectionsPanel.Children.Remove(recommendedAppsSection);
                    }
                    if (this.mAppRecommendationSectionsPanel.Children.Count == 0)
                    {
                        this.mAppRecommendationSectionsPanel.Visibility = Visibility.Collapsed;
                        if (this.mAppRecommendationsGenericMessages != null)
                            this.mAppRecommendationsGenericMessages.Visibility = Visibility.Visible;
                    }
                }
            }
        }

        private void SendAppRecommendationsImpressionStats()
        {
            if (this.mAppRecommendationSectionsPanel == null || this.mAppRecommendationSectionsPanel.Children.Count == 0) return;

            JArray jarray = new JArray();
            RecommendedAppsSection recommendedAppsSection = this.mAppRecommendationSectionsPanel.Children[0] as RecommendedAppsSection;
            for (int i = 0; i < recommendedAppsSection.mAppRecommendationsPanel.Children.Count; i++)
            {
                RecommendedApps recommendedApps = recommendedAppsSection.mAppRecommendationsPanel.Children[i] as RecommendedApps;
                JObject jobject = new JObject
                {
                    {
                        "app_loc",
                        (recommendedApps.AppRecomendation.ExtraPayload["click_generic_action"] == "InstallCDN") ? "cdn" : "gplay"
                    },
                    {
                        "app_pkg",
                        recommendedApps.AppRecomendation.ExtraPayload["click_action_packagename"]
                    },
                    {
                        "is_installed",
                        this.ParentWindow.mAppHandler.IsAppInstalled(recommendedApps.AppRecomendation.ExtraPayload["click_action_packagename"]) ? "true" : "false"
                    },
                    {
                        "app_position",
                        recommendedApps.RecommendedAppPosition.ToString(CultureInfo.InvariantCulture)
                    },
                    {
                        "app_rank",
                        recommendedApps.RecommendedAppRank.ToString(CultureInfo.InvariantCulture)
                    }
                };
                jarray.Add(jobject);
            }
            ClientStats.SendFrontendClickStats("apps_recommendation", "impression", null, null, null, null, null, jarray.ToString(Formatting.None, new JsonConverter[0]));
        }

        private void Search_MouseEnter(object sender, MouseEventArgs e)
        {
            if (this.searchHoverTimer != null)
                this.searchHoverTimer.Start();
        }

        private void search_MouseLeave(object sender, MouseEventArgs e)
        {
            if (this.searchHoverTimer != null)
                this.searchHoverTimer.Stop();

            if (this.mSearchTextBox != null && !this.mSearchTextBox.IsFocused &&
                this.mSearchRecommendationBorder != null && !this.mSearchRecommendationBorder.IsMouseOver &&
                this.mSearchGrid != null && !this.mSearchGrid.IsMouseOver)
            {
                this.HideSearchSuggestions();
            }
        }

        private void OpenSearchSuggestions()
        {
            try
            {
                if (this.mSearchRecommendationBorder != null && this.mSearchRecommendationBorder.Visibility != Visibility.Visible &&
                    (string.IsNullOrEmpty(this.mSearchTextBox.Text) || this.mSearchTextBox.Text == this.defaultSearchBoxText) &&
                    PromotionObject.Instance.SearchRecommendations.Count > 0 && this.mIsShowSearchRecommendations)
                {
                    if (this.searchRecomItems != null)
                    {
                        this.searchRecomItems.Children.Clear();
                        Separator separator = new Separator
                        {
                            Margin = new Thickness(0.0),
                            Style = (base.FindResource(ToolBar.SeparatorStyleKey) as Style)
                        };
                        BlueStacksUIBinding.BindColor(separator, Control.BackgroundProperty, "VerticalSeparator");
                        this.searchRecomItems.Children.Add(separator);
                        Label label = new Label
                        {
                            Content = LocaleStrings.GetLocalizedString("STRING_MOST_SEARCHED_APPS", "")
                        };
                        BlueStacksUIBinding.BindColor(label, Control.ForegroundProperty, "SearchGridForegroundColor");
                        label.FontSize = 14.0;
                        label.Padding = new Thickness(10.0, 5.0, 5.0, 5.0);
                        this.searchRecomItems.Children.Add(label);
                        foreach (KeyValuePair<string, SearchRecommendation> keyValuePair in PromotionObject.Instance.SearchRecommendations)
                        {
                            RecommendedAppItem recommendedAppItem = new RecommendedAppItem();
                            recommendedAppItem.Populate(this.ParentWindow, keyValuePair.Value);
                            recommendedAppItem.Padding = new Thickness(5.0, 0.0, 0.0, 0.0);
                            this.searchRecomItems.Children.Add(recommendedAppItem);
                        }
                    }

                    if (this.mSearchRecommendationBorder != null && this.searchTextBoxBorder != null && this.Mask != null)
                    {
                        this.mSearchRecommendationBorder.CornerRadius = new CornerRadius(0.0, 0.0, this.searchTextBoxBorder.CornerRadius.BottomRight, this.searchTextBoxBorder.CornerRadius.BottomLeft);
                        this.Mask.CornerRadius = new CornerRadius(0.0, this.searchTextBoxBorder.CornerRadius.TopRight, 0.0, 0.0);
                        this.searchTextBoxBorder.CornerRadius = new CornerRadius(this.searchTextBoxBorder.CornerRadius.TopLeft, this.searchTextBoxBorder.CornerRadius.TopRight, 0.0, 0.0);
                        this.mSearchRecommendationBorder.Visibility = Visibility.Visible;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Exception when trying to open search recommendations. " + ex.ToString());
            }
        }

        private void HideSearchSuggestions()
        {
            if (this.mSearchRecommendationBorder != null && this.mSearchRecommendationBorder.Visibility == Visibility.Visible)
            {
                if (this.searchTextBoxBorder != null)
                    this.searchTextBoxBorder.CornerRadius = new CornerRadius(this.searchTextBoxBorder.CornerRadius.TopLeft, this.searchTextBoxBorder.CornerRadius.TopRight, this.mSearchRecommendationBorder.CornerRadius.BottomRight, this.mSearchRecommendationBorder.CornerRadius.BottomLeft);

                if (this.Mask != null)
                    this.Mask.CornerRadius = new CornerRadius(0.0, this.searchTextBoxBorder.CornerRadius.TopRight, this.mSearchRecommendationBorder.CornerRadius.BottomRight, 0.0);

                this.mSearchRecommendationBorder.Visibility = Visibility.Collapsed;
            }
        }

        private void SearchTextBox_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (this.ParentWindow.mWelcomeTab.IsPromotionVisible)
            {
                return;
            }
            if (this.mSearchTextBox != null && this.mSearchTextBox.Text == this.defaultSearchBoxText)
            {
                this.mSearchTextBox.Text = string.Empty;
            }
            this.OpenSearchSuggestions();
            if (this.mSearchTextBox != null)
                BlueStacksUIBinding.BindColor(this.mSearchTextBox, Control.ForegroundProperty, "SearchGridForegroundFocusedColor");
        }

        private void SearchTextBox_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            if (this.mSearchRecommendationBorder != null && !this.mSearchRecommendationBorder.IsMouseOver)
            {
                this.HideSearchSuggestions();
            }
            if (this.ParentWindow.mWelcomeTab.IsPromotionVisible)
            {
                return;
            }
            if (this.mSearchTextBox != null)
            {
                if (string.IsNullOrEmpty(this.mSearchTextBox.Text))
                {
                    this.mSearchTextBox.Text = this.defaultSearchBoxText;
                }
                if (string.Equals(this.mSearchTextBox.Text, this.defaultSearchBoxText, StringComparison.InvariantCulture))
                {
                    BlueStacksUIBinding.BindColor(this.mSearchTextBox, Control.ForegroundProperty, "SearchGridForegroundColor");
                    return;
                }
                BlueStacksUIBinding.BindColor(this.mSearchTextBox, Control.ForegroundProperty, "SearchGridForegroundFocusedColor");
            }
        }

        private void CustomPictureBox_MouseUp(object sender, MouseButtonEventArgs e)
        {
            this.SearchApp();
        }

        private void SearchTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (this.mSearchRecommendationBorder != null && this.mSearchRecommendationBorder.Visibility == Visibility.Visible)
            {
                this.HideSearchSuggestions();
            }
            if (e.Key == Key.Return)
            {
                this.SearchApp();
            }
        }

        private void SearchApp()
        {
            if (this.ParentWindow.mWelcomeTab.IsPromotionVisible)
            {
                return;
            }
            if (this.mSearchTextBox != null && !string.IsNullOrEmpty(this.mSearchTextBox.Text))
            {
                this.ParentWindow.mCommonHandler.SearchAppCenter(this.mSearchTextBox.Text);
            }
        }

        private void GetSearchTextFromCloud()
        {
            new Thread((ThreadStart)delegate
            {
                try
                {
                    this.defaultSearchBoxText = LocaleStrings.GetLocalizedString("STRING_SEARCH", "");
                    string urlWithParams = WebHelper.GetUrlWithParams(WebHelper.GetServerHost() + "/app_center_searchdefaultquery");
                    Logger.Debug("url for search api :" + urlWithParams);
                    string text = BstHttpClient.Get(urlWithParams, null, false, string.Empty, 0, 1, 0, false, "bgp64");
                    Logger.Debug("result for app_center_searchdefaultquery : " + text);
                    JObject jobject = JObject.Parse(text);
                    if ((bool)jobject["success"])
                    {
                        string text2 = jobject["result"].ToString().Trim();
                        if (!string.IsNullOrEmpty(text2))
                        {
                            this.defaultSearchBoxText = text2;
                        }
                        Logger.Debug("response from search text cloud api :" + text2);
                    }
                }
                catch (Exception ex)
                {
                    Logger.Warning("Failed to fetch text from cloud... Err : " + ex.ToString());
                }
                base.Dispatcher.Invoke(new Action(delegate
                {
                    if (this.mSearchTextBox != null)
                        this.mSearchTextBox.Text = this.defaultSearchBoxText;
                }), new object[0]);
            })
            {
                IsBackground = true
            }.Start();
        }

        private void SetWallpaper()
        {
            if (File.Exists(HomeAppManager.BackgroundImagePath) && this.mBackgroundImage != null)
            {
                this.mBackgroundImage.IsFullImagePath = true;
                this.mBackgroundImage.ImageName = HomeAppManager.BackgroundImagePath;
            }
        }

        private void HomeApp_BackgroundPromotionHandler(object sender, EventArgs e)
        {
            base.Dispatcher.Invoke(new Action(delegate
            {
                if (string.IsNullOrEmpty(PromotionObject.Instance.BackgroundPromotionImagePath))
                {
                    this.SetWallpaper();
                    return;
                }
                if (this.mBackgroundImage != null)
                {
                    this.mBackgroundImage.IsFullImagePath = true;
                    this.mBackgroundImage.ImageName = PromotionObject.Instance.BackgroundPromotionImagePath;
                }
            }), new object[0]);
        }

        internal void RestoreWallpaperImage()
        {
            if (this.mBackgroundImage != null)
            {
                this.mBackgroundImage.IsFullImagePath = false;
                this.mBackgroundImage.ImageName = "fancybg.jpg";
            }
            try
            {
                if (File.Exists(HomeAppManager.BackgroundImagePath))
                {
                    File.Delete(HomeAppManager.BackgroundImagePath);
                }
            }
            catch (Exception ex)
            {
                Logger.Error("Exception in deletion of image:" + ex.ToString());
            }
        }

        internal void ApplyWallpaperImage()
        {
            if (this.mBackgroundImage != null)
            {
                this.mBackgroundImage.ImageName = HomeAppManager.BackgroundImagePath;
                this.mBackgroundImage.ReloadImages();
            }
        }

        private void mAppSettingsPopup_Opened(object sender, EventArgs e)
        {
            if (this.mAppSettings != null)
                this.mAppSettings.IsEnabled = false;
        }

        private void mAppSettingsPopup_Closed(object sender, EventArgs e)
        {
            if (this.mAppSettings != null)
                this.mAppSettings.IsEnabled = true;
        }

        private void mInstallApkGrid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            new DownloadInstallApk(this.ParentWindow).ChooseAndInstallApk();
        }

        private void mDeleteAppsGrid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            this.ParentWindow.StaticComponents.ShowUninstallButtons(true);
            if (this.mAppSettingsPopup != null)
                this.mAppSettingsPopup.IsOpen = false;
        }

        private void Grid_MouseEnter(object sender, MouseEventArgs e)
        {
            BlueStacksUIBinding.BindColor(sender as Grid, Panel.BackgroundProperty, "ContextMenuItemBackgroundHoverColor");
        }

        private void Grid_MouseLeave(object sender, MouseEventArgs e)
        {
            if (sender is Grid grid)
                grid.Background = Brushes.Transparent;
        }

        private void mAppSettings_MouseEnter(object sender, MouseEventArgs e)
        {
            if (this.mAppSettingsPopup != null)
                this.mAppSettingsPopup.IsOpen = true;
        }
    }
}