using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using BlueStacks.Common;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000105 RID: 261
	public partial class ExtensionPopupControl : UserControl
	{
		// Token: 0x06000AE1 RID: 2785 RVA: 0x00008EFC File Offset: 0x000070FC
		public ExtensionPopupControl()
		{
			this.InitializeComponent();
		}

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000AE2 RID: 2786 RVA: 0x0003DAC8 File Offset: 0x0003BCC8
		// (remove) Token: 0x06000AE3 RID: 2787 RVA: 0x0003DB00 File Offset: 0x0003BD00
		public event EventHandler DownloadClicked;

		// Token: 0x06000AE4 RID: 2788 RVA: 0x0003DB38 File Offset: 0x0003BD38
		internal void LoadExtensionPopupFromFolder(string folderPath)
		{
			if (!Path.IsPathRooted(folderPath))
			{
				folderPath = Path.Combine(CustomPictureBox.AssetsDir, folderPath);
			}
			if (Directory.Exists(folderPath))
			{
				try
				{
					string text = Path.Combine(folderPath, "extensionPopup.json");
					if (File.Exists(text))
					{
						ExtensionPopupControl.ExtensionPopupContext extensionPopupContext = ExtensionPopupControl.ExtensionPopupContext.ReadJson(JObject.Parse(File.ReadAllText(text)));
						this.slideShow.ImagesFolderPath = folderPath;
						this.ApplyContext(extensionPopupContext);
					}
				}
				catch (Exception ex)
				{
					Logger.Error("Error while trying to read extensionpopup.json from " + folderPath + "." + ex.ToString());
				}
			}
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x0003DBCC File Offset: 0x0003BDCC
		private void ApplyContext(ExtensionPopupControl.ExtensionPopupContext context)
		{
			BlueStacksUIBinding.Bind(this.mTitle, context.Title);
			BlueStacksUIBinding.Bind(this.mSubTitle, context.SubTitle);
			BlueStacksUIBinding.Bind(this.mTagLine, context.TagLine, "");
			BlueStacksUIBinding.Bind(this.mDescription, context.Description, "");
			if (context.features != null && context.features.Any<string>())
			{
				BlueStacksUIBinding.Bind(this.mFeaturesText, context.FeaturesText, "");
				using (IEnumerator<string> enumerator = context.features.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string text = enumerator.Current;
						TextBlock textBlock = new TextBlock
						{
							FontSize = 13.0
						};
						BlueStacksUIBinding.BindColor(textBlock, Control.ForegroundProperty, "SettingsWindowTabMenuItemForeground");
						textBlock.Margin = new Thickness(7.0, 0.0, 0.0, 5.0);
						textBlock.TextWrapping = TextWrapping.Wrap;
						BlueStacksUIBinding.Bind(textBlock, text, "");
						TextBlock textBlock2 = new TextBlock
						{
							Text = "•"
						};
						BlueStacksUIBinding.BindColor(textBlock2, Control.ForegroundProperty, "SettingsWindowTabMenuItemForeground");
						textBlock2.FontSize = 13.0;
						textBlock2.FontWeight = FontWeights.Bold;
						textBlock2.Margin = new Thickness(0.0, 0.0, 0.0, 5.0);
						BulletDecorator bulletDecorator = new BulletDecorator
						{
							Bullet = textBlock2,
							Child = textBlock
						};
						this.mFeaturesStack.Children.Add(bulletDecorator);
					}
					goto IL_01B7;
				}
			}
			this.mFeaturesText.Text = "";
			IL_01B7:
			if (context.ExtensionDetails != null && context.ExtensionDetails.Any<KeyValuePair<string, string>>())
			{
				BlueStacksUIBinding.Bind(this.mDetailsText, context.ExtensionDetailText, "");
				using (IEnumerator<KeyValuePair<string, string>> enumerator2 = context.ExtensionDetails.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						KeyValuePair<string, string> keyValuePair = enumerator2.Current;
						Grid grid = new Grid();
						grid.ColumnDefinitions.Add(new ColumnDefinition
						{
							Width = new GridLength(1.0, GridUnitType.Star)
						});
						grid.ColumnDefinitions.Add(new ColumnDefinition
						{
							Width = new GridLength(1.6, GridUnitType.Star)
						});
						TextBlock textBlock3 = new TextBlock
						{
							FontSize = 13.0
						};
						BlueStacksUIBinding.BindColor(textBlock3, Control.ForegroundProperty, "SettingsWindowTabMenuItemForeground");
						textBlock3.Margin = new Thickness(0.0, 0.0, 0.0, 5.0);
						textBlock3.TextWrapping = TextWrapping.Wrap;
						BlueStacksUIBinding.Bind(textBlock3, keyValuePair.Key, "");
						grid.Children.Add(textBlock3);
						Grid.SetColumn(textBlock3, 0);
						TextBlock textBlock4 = new TextBlock
						{
							FontSize = 13.0
						};
						BlueStacksUIBinding.BindColor(textBlock4, Control.ForegroundProperty, "SettingsWindowTabMenuItemForeground");
						textBlock4.Margin = new Thickness(7.0, 0.0, 0.0, 5.0);
						textBlock4.TextWrapping = TextWrapping.Wrap;
						BlueStacksUIBinding.Bind(textBlock4, keyValuePair.Value, "");
						grid.Children.Add(textBlock4);
						Grid.SetColumn(textBlock4, 1);
						this.mDetailsStack.Children.Add(grid);
					}
					return;
				}
			}
			this.mDetailsText.Text = "";
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x00008D51 File Offset: 0x00006F51
		private void CloseBtn_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			BlueStacksUIUtils.CloseContainerWindow(this);
		}

		// Token: 0x06000AE7 RID: 2791 RVA: 0x00008F0A File Offset: 0x0000710A
		private void mDownloadButton_Click(object sender, RoutedEventArgs e)
		{
			Logger.Info("Clicked DownloadNow Button");
			EventHandler downloadClicked = this.DownloadClicked;
			if (downloadClicked == null)
			{
				return;
			}
			downloadClicked(sender, e);
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x00008F28 File Offset: 0x00007128
		private void DetailsStack_Initialized(object sender, EventArgs e)
		{
			this.mDetailsStack = sender as StackPanel;
		}

		// Token: 0x06000AE9 RID: 2793 RVA: 0x00008F36 File Offset: 0x00007136
		private void DetailsText_Initialized(object sender, EventArgs e)
		{
			this.mDetailsText = sender as TextBlock;
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x00008F44 File Offset: 0x00007144
		private void TagLine_Initialized(object sender, EventArgs e)
		{
			this.mTagLine = sender as TextBlock;
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x00008F52 File Offset: 0x00007152
		private void Description_Initialized(object sender, EventArgs e)
		{
			this.mDescription = sender as TextBlock;
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x00008F60 File Offset: 0x00007160
		private void FeaturesText_Initialized(object sender, EventArgs e)
		{
			this.mFeaturesText = sender as TextBlock;
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x00008F6E File Offset: 0x0000716E
		private void FeaturesStack_Initialized(object sender, EventArgs e)
		{
			this.mFeaturesStack = sender as StackPanel;
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x0003DFB4 File Offset: 0x0003C1B4

		// Token: 0x0400068C RID: 1676
		private StackPanel mFeaturesStack;

		// Token: 0x0400068D RID: 1677
		private StackPanel mDetailsStack;

		// Token: 0x0400068E RID: 1678
		private TextBlock mDetailsText;

		// Token: 0x0400068F RID: 1679
		private TextBlock mTagLine;

		// Token: 0x04000690 RID: 1680
		private TextBlock mDescription;
		private TextBlock mFeaturesText;

		// Token: 0x02000106 RID: 262
		[JsonObject(MemberSerialization.OptIn)]
		internal class ExtensionPopupContext
		{
			// Token: 0x06000AF1 RID: 2801 RVA: 0x00008F7C File Offset: 0x0000717C
			public static ExtensionPopupControl.ExtensionPopupContext ReadJson(JObject input)
			{
				ExtensionPopupControl.ExtensionPopupContext extensionPopupContext = input.ToObject<ExtensionPopupControl.ExtensionPopupContext>();
				extensionPopupContext.features = input["features"].ToIenumerableString();
				extensionPopupContext.ExtensionDetails = input["ExtensionDetails"].ToStringStringEnumerableKvp();
				return extensionPopupContext;
			}

			// Token: 0x06000AF2 RID: 2802 RVA: 0x0003E130 File Offset: 0x0003C330
			public void WriteJson(JObject writer)
			{
				writer.Add("Title", this.Title);
				writer.Add("SubTitle", this.SubTitle);
				writer.Add("TagLine", this.TagLine);
				writer.Add("Description", this.Description);
				writer.Add("FeaturesText", this.FeaturesText);
				writer.Add("features", new JArray { this.features.ToList<string>() });
				writer.Add("ExtensionDetailText", this.ExtensionDetailText);
				writer.Add("ExtensionDetails");
				foreach (KeyValuePair<string, string> keyValuePair in this.ExtensionDetails)
				{
					writer.Add(keyValuePair.Key, keyValuePair.Value);
				}
			}

			// Token: 0x04000699 RID: 1689
			[JsonProperty("Title", NullValueHandling = NullValueHandling.Ignore)]
			internal string Title;

			// Token: 0x0400069A RID: 1690
			[JsonProperty("SubTitle", NullValueHandling = NullValueHandling.Ignore)]
			internal string SubTitle;

			// Token: 0x0400069B RID: 1691
			[JsonProperty("TagLine", NullValueHandling = NullValueHandling.Ignore)]
			internal string TagLine;

			// Token: 0x0400069C RID: 1692
			[JsonProperty("Description", NullValueHandling = NullValueHandling.Ignore)]
			internal string Description;

			// Token: 0x0400069D RID: 1693
			[JsonProperty("FeaturesText", NullValueHandling = NullValueHandling.Ignore)]
			internal string FeaturesText;

			// Token: 0x0400069E RID: 1694
			[JsonProperty("dummyFeatures", NullValueHandling = NullValueHandling.Ignore)]
			internal IEnumerable<string> features;

			// Token: 0x0400069F RID: 1695
			[JsonProperty("ExtensionDetailText", NullValueHandling = NullValueHandling.Ignore)]
			internal string ExtensionDetailText;

			// Token: 0x040006A0 RID: 1696
			[JsonProperty("dummyExtensionDetails", NullValueHandling = NullValueHandling.Ignore)]
			internal IEnumerable<KeyValuePair<string, string>> ExtensionDetails;
		}
	}
}
