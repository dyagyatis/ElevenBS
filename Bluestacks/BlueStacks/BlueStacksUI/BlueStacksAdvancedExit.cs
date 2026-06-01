using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020000C9 RID: 201
	public partial class BlueStacksAdvancedExit : UserControl, IDimOverlayControl
	{
		// Token: 0x17000222 RID: 546
		// (get) Token: 0x0600080C RID: 2060 RVA: 0x000047CF File Offset: 0x000029CF
		// (set) Token: 0x0600080D RID: 2061 RVA: 0x000047D2 File Offset: 0x000029D2
		bool IDimOverlayControl.IsCloseOnOverLayClick
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x0600080E RID: 2062 RVA: 0x000072BC File Offset: 0x000054BC
		// (set) Token: 0x0600080F RID: 2063 RVA: 0x000072C4 File Offset: 0x000054C4
		public bool ShowControlInSeparateWindow { get; set; } = true;

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000810 RID: 2064 RVA: 0x000072CD File Offset: 0x000054CD
		// (set) Token: 0x06000811 RID: 2065 RVA: 0x000072D5 File Offset: 0x000054D5
		public bool ShowTransparentWindow { get; set; }

		// Token: 0x06000812 RID: 2066 RVA: 0x000072DE File Offset: 0x000054DE
		bool IDimOverlayControl.Close()
		{
			this.Close();
			return true;
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x00004821 File Offset: 0x00002A21
		bool IDimOverlayControl.Show()
		{
			base.Visibility = Visibility.Visible;
			return true;
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x000072E8 File Offset: 0x000054E8
		public BlueStacksAdvancedExit(MainWindow window)
		{
			this.ParentWindow = window;
			this.InitializeComponent();
			this.AddOptions();
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x0000731A File Offset: 0x0000551A
		private void AddOptions()
		{
			this.GenerateOptions("STRING_QUIT_BLUESTACKS", LocaleStringsConstants.ExitOptions);
			this.AddLineSeperator();
			this.GenerateOptions("STRING_RESTART", LocaleStringsConstants.RestartOptions);
			this.AddLineSeperator();
			this.GenerateCheckBox();
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x0002D830 File Offset: 0x0002BA30
		private void AddLineSeperator()
		{
			Border border = new Border
			{
				Opacity = 0.5,
				Height = 1.0,
				Margin = new Thickness(0.0, 10.0, 0.0, 0.0)
			};
			BlueStacksUIBinding.BindColor(border, Border.BackgroundProperty, "SettingsWindowTabMenuItemForeground");
			this.mOptionsStackPanel.Children.Add(border);
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x0002D8B4 File Offset: 0x0002BAB4
		private void GenerateCheckBox()
		{
			CustomCheckbox customCheckbox = new CustomCheckbox();
			BlueStacksUIBinding.Bind(customCheckbox, "STRING_DOWNLOAD_GOOGLE_APP_POPUP_STRING_04");
			if (customCheckbox.Image != null)
			{
				customCheckbox.Image.Height = 14.0;
				customCheckbox.Image.Width = 14.0;
			}
			customCheckbox.Height = 20.0;
			customCheckbox.Margin = new Thickness(0.0, 10.0, 0.0, 0.0);
			customCheckbox.IsChecked = new bool?(false);
			customCheckbox.Checked += this.DontShowAgainCB_Checked;
			customCheckbox.Unchecked += this.DontShowAgainCB_Unchecked;
			this.mOptionsStackPanel.Children.Add(customCheckbox);
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x0000734E File Offset: 0x0000554E
		private void DontShowAgainCB_Checked(object sender, RoutedEventArgs e)
		{
			RegistryManager.Instance.IsQuitOptionSaved = true;
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x0000735B File Offset: 0x0000555B
		private void DontShowAgainCB_Unchecked(object sender, RoutedEventArgs e)
		{
			RegistryManager.Instance.IsQuitOptionSaved = false;
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x0002D984 File Offset: 0x0002BB84
		private void GenerateOptions(string title, string[] childrenKeys)
		{
			TextBlock textBlock = new TextBlock();
			BlueStacksUIBinding.Bind(textBlock, title, "");
			textBlock.Padding = new Thickness(0.0);
			textBlock.FontSize = 16.0;
			textBlock.Margin = new Thickness(0.0, 10.0, 0.0, 0.0);
			BlueStacksUIBinding.BindColor(textBlock, Control.ForegroundProperty, "SettingsWindowTabMenuItemSelectedForeground");
			textBlock.FontWeight = FontWeights.Normal;
			textBlock.HorizontalAlignment = HorizontalAlignment.Left;
			textBlock.VerticalAlignment = VerticalAlignment.Center;
			this.mOptionsStackPanel.Children.Add(textBlock);
			foreach (string text in childrenKeys)
			{
				CustomRadioButton customRadioButton = new CustomRadioButton();
				customRadioButton.Checked += this.Btn_Checked;
				customRadioButton.HorizontalAlignment = HorizontalAlignment.Left;
				BlueStacksUIBinding.Bind(customRadioButton, text);
				customRadioButton.Tag = text;
				customRadioButton.Margin = new Thickness(0.0, 10.0, 0.0, 5.0);
				this.mOptionsStackPanel.Children.Add(customRadioButton);
				if (text == this.mCurrentGlobalDefault)
				{
					customRadioButton.IsChecked = new bool?(true);
				}
			}
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x00007368 File Offset: 0x00005568
		private void Btn_Checked(object sender, RoutedEventArgs e)
		{
			RegistryManager.Instance.QuitDefaultOption = (sender as CustomRadioButton).Tag.ToString();
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x0600081C RID: 2076 RVA: 0x00007384 File Offset: 0x00005584
		public CustomButton YesButton
		{
			get
			{
				return this.mYesButton;
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x0600081D RID: 2077 RVA: 0x0000738C File Offset: 0x0000558C
		public CustomButton NoButton
		{
			get
			{
				return this.mNoButton;
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x0600081E RID: 2078 RVA: 0x00007394 File Offset: 0x00005594
		public CustomPictureBox CrossButton
		{
			get
			{
				return this.mCrossButtonPictureBox;
			}
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x0002DADC File Offset: 0x0002BCDC
		internal bool Close()
		{
			try
			{
				BlueStacksUIUtils.CloseContainerWindow(this);
				this.ParentWindow.HideDimOverlay();
				base.Visibility = Visibility.Hidden;
				return true;
			}
			catch (Exception ex)
			{
				Logger.Error("Exception while trying to close the advanced exit from dimoverlay " + ex.ToString());
			}
			return false;
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x0000739C File Offset: 0x0000559C
		private void Close_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.Close();
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x0000739C File Offset: 0x0000559C
		private void MYesButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.Close();
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x0000739C File Offset: 0x0000559C
		private void MNoButton_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.Close();
		}

		// Token: 0x04000470 RID: 1136
		private MainWindow ParentWindow;

		// Token: 0x04000471 RID: 1137
		private string mCurrentGlobalDefault = RegistryManager.Instance.QuitDefaultOption;
	}
}
