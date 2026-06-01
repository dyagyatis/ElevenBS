using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI.Controls
{
	// Token: 0x020002B4 RID: 692
	public partial class ChangeThemeWindow : UserControl
	{
		// Token: 0x06001991 RID: 6545 RVA: 0x000114A6 File Offset: 0x0000F6A6
		public ChangeThemeWindow(MainWindow parentWindow)
		{
			this.InitializeComponent();
			this.ParentWindow = parentWindow;
			this.ThemesDrawer = this.mThemesDrawerScrollBar.Content as WrapPanel;
			this.AddSkinImages();
		}

		// Token: 0x06001992 RID: 6546 RVA: 0x00098AA4 File Offset: 0x00096CA4
		public void AddSkinImages()
		{
			try
			{
				this.ThemesDrawer.Children.Clear();
				foreach (string text in Directory.GetDirectories(RegistryManager.Instance.ClientInstallDir))
				{
					if (File.Exists(Path.Combine(text, "ThemeThumbnail.png")))
					{
						string themeName = BlueStacksUIColorManager.GetThemeName(text);
						SkinSelectorControl skinSelectorControl = new SkinSelectorControl
						{
							Visibility = Visibility.Visible,
							HorizontalAlignment = HorizontalAlignment.Center,
							VerticalAlignment = VerticalAlignment.Top
						};
						skinSelectorControl.mThemeImage.Visibility = Visibility.Visible;
						skinSelectorControl.mThemeName.Visibility = Visibility.Visible;
						skinSelectorControl.mThemeImage.IsFullImagePath = true;
						skinSelectorControl.mThemeImage.ImageName = Path.Combine(text, "ThemeThumbnail.png");
						skinSelectorControl.mThemeCheckButton.Height = 30.0;
						skinSelectorControl.mThemeName.ToolTip = themeName;
						skinSelectorControl.mThemeName.Width = double.NaN;
						skinSelectorControl.mThemeCheckButton.Width = double.NaN;
						skinSelectorControl.mThemeName.Text = themeName;
						BlueStacksUIBinding.BindColor(skinSelectorControl.mThemeName, TextBlock.ForegroundProperty, "ContextMenuItemForegroundColor");
						skinSelectorControl.mThemeCheckButton.Tag = Path.GetFileName(text);
						skinSelectorControl.mThemeCheckButton.Click += this.ThemeApplyButton_Click;
						if (string.Compare(RegistryManager.ClientThemeName, Path.GetFileName(text), StringComparison.OrdinalIgnoreCase) == 0)
						{
							skinSelectorControl.mThemeAppliedText.Text = LocaleStrings.GetLocalizedString("STRING_APPLIED", "");
							skinSelectorControl.mThemeAppliedText.Visibility = Visibility.Visible;
							skinSelectorControl.mThemeAppliedText.Margin = new Thickness(0.0, 3.0, 4.0, 0.0);
						}
						else
						{
							skinSelectorControl.mThemeCheckButton.ButtonColor = ButtonColors.Blue;
							skinSelectorControl.mThemeCheckButton.IsEnabled = true;
							skinSelectorControl.mThemeCheckButton.Content = LocaleStrings.GetLocalizedString("STRING_APPLY", "");
							skinSelectorControl.mThemeCheckButton.Visibility = Visibility.Visible;
						}
						this.ThemesDrawer.Children.Add(skinSelectorControl);
						this.mThemesDrawerScrollBar.Visibility = Visibility.Visible;
					}
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Error in populating themes in skin widget " + ex.ToString());
			}
		}

		// Token: 0x06001993 RID: 6547 RVA: 0x00098D04 File Offset: 0x00096F04
		private void ThemeApplyButton_Click(object sender, RoutedEventArgs e)
		{
			Logger.Info("Clicked theme apply button");
			string text = (sender as CustomButton).Tag.ToString();
			this.ParentWindow.Utils.ApplyTheme(text);
			this.AddSkinImages();
			this.ParentWindow.Utils.RestoreWallpaperImageForAllVms();
		}

		// Token: 0x06001994 RID: 6548 RVA: 0x00008D51 File Offset: 0x00006F51
		private void mCrossButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			BlueStacksUIUtils.CloseContainerWindow(this);
		}

		// Token: 0x06001995 RID: 6549 RVA: 0x00007C6A File Offset: 0x00005E6A
		private void mCrossButton_PreviewMouseDown(object sender, MouseButtonEventArgs e)
		{
			e.Handled = true;
		}

		// Token: 0x04001023 RID: 4131
		private WrapPanel ThemesDrawer;

		// Token: 0x04001024 RID: 4132
		private MainWindow ParentWindow;
	}
}
