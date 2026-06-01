using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000101 RID: 257
	public partial class OtsFeedbackControl : UserControl
	{
		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000ABD RID: 2749 RVA: 0x00008D2B File Offset: 0x00006F2B
		// (set) Token: 0x06000ABE RID: 2750 RVA: 0x00008D33 File Offset: 0x00006F33
		public MainWindow ParentWindow { get; set; }

		// Token: 0x06000ABF RID: 2751 RVA: 0x00008D3C File Offset: 0x00006F3C
		public OtsFeedbackControl(MainWindow window)
		{
			this.InitializeComponent();
			this.ParentWindow = window;
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x00008D51 File Offset: 0x00006F51
		private void CloseBtn_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			BlueStacksUIUtils.CloseContainerWindow(this);
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x0003CF04 File Offset: 0x0003B104
		private void SubmitButton_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				if (this.TestEmail(this.txtEmail.Text) && this.TestPhone(this.txtPhone.Text))
				{
					ClientStats.SendMiscellaneousStatsAsync("OTSFeedback", RegistryManager.Instance.UserGuid, RegistryManager.Instance.ClientVersion, this.txtDescIssue.Text, this.txtEmail.Text, this.txtPhone.Text, null, null, null);
					new Thread((ThreadStart)delegate
					{
						try
						{
							new Process
							{
								StartInfo = 
								{
									Arguments = "-silent",
									FileName = Path.Combine(RegistryStrings.InstallDir, "HD-LogCollector.exe")
								}
							}.Start();
						}
						catch (Exception ex2)
						{
							Logger.Error("Exception in starting HD-logCollector.exe: " + ex2.ToString());
						}
					})
					{
						IsBackground = true
					}.Start();
					BlueStacksUIUtils.CloseContainerWindow(this);
					CustomMessageWindow customMessageWindow = new CustomMessageWindow();
					customMessageWindow.ImageName = "help";
					customMessageWindow.TitleTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_THANK_YOU", "");
					customMessageWindow.BodyTextBlock.Text = LocaleStrings.GetLocalizedString("STRING_APPRECIATE_FEEDBACK", "");
					customMessageWindow.AddButton(ButtonColors.Blue, LocaleStrings.GetLocalizedString("STRING_CLOSE", ""), null, null, false, null);
					customMessageWindow.Owner = this.ParentWindow;
					this.ParentWindow.ShowDimOverlay(null);
					customMessageWindow.ShowDialog();
					this.ParentWindow.HideDimOverlay();
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Exception in Submitting ots feedback " + ex.ToString());
			}
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x00008D59 File Offset: 0x00006F59
		private bool TestEmail(string text)
		{
			BlueStacksUIBinding.BindColor(this.txtEmailBorder, Border.BorderBrushProperty, "SettingsWindowTabMenuItemForeground");
			if (!Regex.IsMatch(text, "^(?(\")(\".+?(?<!\\\\)\"@)|(([0-9a-z]((\\.(?!\\.))|[-!#\\$%&'\\*\\+/=\\?\\^`\\{\\}\\|~\\w])*)(?<=[0-9a-z])@))(?(\\[)(\\[(\\d{1,3}\\.){3}\\d{1,3}\\])|(([0-9a-z][-0-9a-z]*[0-9a-z]*\\.)+[a-z0-9][\\-a-z0-9]{0,22}[a-z0-9]))$", RegexOptions.IgnoreCase))
			{
				this.txtEmailBorder.BorderBrush = Brushes.Red;
				return false;
			}
			return true;
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x00008D91 File Offset: 0x00006F91
		private bool TestPhone(string text)
		{
			BlueStacksUIBinding.BindColor(this.txtPhoneBorder, Border.BorderBrushProperty, "SettingsWindowTabMenuItemForeground");
			if (!Regex.IsMatch(text, OtsFeedbackControl.MakeCombinedPattern(OtsFeedbackControl.m_Phone_Patterns), RegexOptions.IgnoreCase))
			{
				this.txtPhoneBorder.BorderBrush = Brushes.Red;
				return false;
			}
			return true;
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x00008DCE File Offset: 0x00006FCE
		private static string MakeCombinedPattern(IEnumerable<string> patterns)
		{
			return string.Join("|", patterns.Select((string item) => "(" + item + ")").ToArray<string>());
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x00008E04 File Offset: 0x00007004
		private void txtEmail_TextChanged(object sender, TextChangedEventArgs e)
		{
			this.TestEmail(this.txtEmail.Text);
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x00008E18 File Offset: 0x00007018
		private void txtPhone_TextChanged(object sender, TextChangedEventArgs e)
		{
			this.TestPhone(this.txtPhone.Text);
		}

		// Token: 0x0400066F RID: 1647
		private static List<string> m_Phone_Patterns = new List<string> { "^[\\d\\s-\\+]{5,15}$" };
	}
}


