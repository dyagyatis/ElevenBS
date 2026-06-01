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
	// Token: 0x0200010A RID: 266
	public partial class QuitActionElement : UserControl
	{
		// Token: 0x06000B0B RID: 2827 RVA: 0x00009054 File Offset: 0x00007254
		public QuitActionElement(MainWindow window, QuitPopupControl qpc)
		{
			this.ParentWindow = window;
			this.ParentQuitPopup = qpc;
			this.InitializeComponent();
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000B0C RID: 2828 RVA: 0x00009091 File Offset: 0x00007291
		// (set) Token: 0x06000B0D RID: 2829 RVA: 0x00009099 File Offset: 0x00007299
		public string ParentPopupTag { get; set; } = string.Empty;

		// Token: 0x06000B0E RID: 2830 RVA: 0x0003EA44 File Offset: 0x0003CC44
		private void SetProperties(QuitActionItem item)
		{
			string text = QuitActionCollection.Actions[item][QuitActionItemProperty.CallToAction];
			this.mBodyTextBlock.Text = QuitActionCollection.Actions[item][QuitActionItemProperty.BodyText];
			this.mMainImage.ImageName = QuitActionCollection.Actions[item][QuitActionItemProperty.ImageName];
			this.mHyperlinkTextBlock.Text = QuitActionCollection.Actions[item][QuitActionItemProperty.ActionText];
			this.mQuitActionValue = QuitActionCollection.Actions[item][QuitActionItemProperty.ActionValue];
			this.mCTAEventName = QuitActionCollection.Actions[item][QuitActionItemProperty.StatEventName];
			this.mCallToAction = (QuitActionItemCTA)Enum.Parse(typeof(QuitActionItemCTA), text, true);
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000B0F RID: 2831 RVA: 0x000090A2 File Offset: 0x000072A2
		// (set) Token: 0x06000B10 RID: 2832 RVA: 0x000090B4 File Offset: 0x000072B4
		public QuitActionItem ActionElement
		{
			get
			{
				return (QuitActionItem)base.GetValue(QuitActionElement.ActionElementProperty);
			}
			set
			{
				base.SetValue(QuitActionElement.ActionElementProperty, value);
			}
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x0003EB04 File Offset: 0x0003CD04
		private static void ActionElementPropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			QuitActionElement quitActionElement = d as QuitActionElement;
			if (!DesignerProperties.GetIsInDesignMode(quitActionElement))
			{
				quitActionElement.SetProperties((QuitActionItem)e.NewValue);
			}
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x0003EB34 File Offset: 0x0003CD34
		private void QAE_PreviewMouseUp(object sender, MouseButtonEventArgs e)
		{
			try
			{
				switch (this.mCallToAction)
				{
				case QuitActionItemCTA.OpenLinkInBrowser:
					if (!string.IsNullOrEmpty(this.mQuitActionValue))
					{
						BlueStacksUIUtils.OpenUrl(this.mQuitActionValue);
					}
					this.SendCTAStat();
					break;
				case QuitActionItemCTA.OpenAppCenter:
					this.OpenAppCenter();
					this.ParentQuitPopup.Close();
					this.SendCTAStat();
					break;
				case QuitActionItemCTA.OpenApplication:
					if (!string.IsNullOrEmpty(this.mQuitActionValue))
					{
						Process.Start(this.mQuitActionValue);
					}
					this.SendCTAStat();
					break;
				}
			}
			catch (Exception ex)
			{
				Logger.Info("Some error while CallToAction of QuitPopup. Ex: {0}", new object[] { ex });
			}
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x0003EBE0 File Offset: 0x0003CDE0
		private void OpenAppCenter()
		{
			try
			{
				MainWindow parentWindow = this.ParentWindow;
				if (parentWindow != null)
				{
					parentWindow.Utils.HandleApplicationBrowserClick(BlueStacksUIUtils.GetAppCenterUrl(null), LocaleStrings.GetLocalizedString("STRING_APP_CENTER", ""), "appcenter", false, "");
				}
			}
			catch (Exception ex)
			{
				Logger.Error("Couldn't open app center. Ex: {0}", new object[] { ex });
			}
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x000090C7 File Offset: 0x000072C7
		private void SendCTAStat()
		{
			ClientStats.SendLocalQuitPopupStatsAsync(this.ParentPopupTag, this.mCTAEventName);
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x000090DA File Offset: 0x000072DA
		private void QAE_MouseEnter(object sender, MouseEventArgs e)
		{
			this.mExternalLinkImage.Visibility = Visibility.Hidden;
			BlueStacksUIBinding.BindColor(this.maskBorder, Border.BackgroundProperty, "ContextMenuItemBackgroundHoverColor");
			base.Cursor = Cursors.Hand;
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x00009108 File Offset: 0x00007308
		private void QAE_MouseLeave(object sender, MouseEventArgs e)
		{
			this.mExternalLinkImage.Visibility = Visibility.Hidden;
			BlueStacksUIBinding.BindColor(this.maskBorder, Border.BackgroundProperty, "LightBandingColor");
			base.Cursor = Cursors.Arrow;
		}

		// Token: 0x040006B3 RID: 1715
		private MainWindow ParentWindow;

		// Token: 0x040006B4 RID: 1716
		private QuitPopupControl ParentQuitPopup;

		// Token: 0x040006B5 RID: 1717
		private string mQuitActionValue = string.Empty;

		// Token: 0x040006B6 RID: 1718
		private string mCTAEventName = string.Empty;

		// Token: 0x040006B7 RID: 1719
		private QuitActionItemCTA mCallToAction;

		// Token: 0x040006B9 RID: 1721
		public static readonly DependencyProperty ActionElementProperty = DependencyProperty.Register("ActionElement", typeof(QuitActionItem), typeof(QuitActionElement), new PropertyMetadata(QuitActionItem.None, new PropertyChangedCallback(QuitActionElement.ActionElementPropertyChangedCallback)));
	}
}
