using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media.Imaging;
using BlueStacks.Common;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020000E7 RID: 231
	public partial class ImageTranslateControl : UserControl, IDimOverlayControl
	{
		// Token: 0x17000237 RID: 567
		// (get) Token: 0x060009A5 RID: 2469 RVA: 0x000082BC File Offset: 0x000064BC
		// (set) Token: 0x060009A6 RID: 2470 RVA: 0x000082C3 File Offset: 0x000064C3
		public static ImageTranslateControl Instance { get; private set; }

		// Token: 0x060009A7 RID: 2471 RVA: 0x000363A4 File Offset: 0x000345A4
		public ImageTranslateControl(MainWindow parentWindow)
		{
			this.InitializeComponent();
			ImageTranslateControl.Instance = this;
			this.ParentWindow = parentWindow;
			if (this.ParentWindow != null)
			{
				base.Width = parentWindow.FrontendParentGrid.ActualWidth;
				base.Height = parentWindow.FrontendParentGrid.ActualHeight;
			}
			this.mLoadingImage.Visibility = Visibility.Visible;
			this.mFrontEndImage.Visibility = Visibility.Collapsed;
			this.mTopBar.Visibility = Visibility.Collapsed;
			this.mBootText.Visibility = Visibility.Visible;
			this.mBootText.Text = LocaleStrings.GetLocalizedString("STRING_LOADING_MESSAGE", "");
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x000082CB File Offset: 0x000064CB
		private void UserControl_Loaded(object sender, RoutedEventArgs e)
		{
			Window.GetWindow(this).KeyDown += this.UserControl_KeyDown;
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x0003644C File Offset: 0x0003464C
		public void GetTranslateImage(Bitmap bitmap)
		{
			if (bitmap != null)
			{
				this.httpBackGroundThread = new Thread((ThreadStart)delegate
				{
					using (MemoryStream memoryStream = new MemoryStream())
					{
						try
						{
							bitmap.Save(memoryStream, ImageFormat.Jpeg);
							memoryStream.Position = 0L;
							Dictionary<string, object> dictionary = new Dictionary<string, object>();
							string text = RegistryManager.Instance.UserSelectedLocale;
							text = text.Substring(0, 2);
							if (string.Equals(text, "zh-CN", StringComparison.InvariantCulture) || string.Equals(text, "zh-TW", StringComparison.InvariantCulture))
							{
								text = RegistryManager.Instance.UserSelectedLocale;
							}
							if (!string.IsNullOrEmpty(RegistryManager.Instance.TargetLocale))
							{
								text = RegistryManager.Instance.TargetLocale;
							}
							dictionary.Add("locale", text);
							dictionary.Add("inputImage", new FormFile
							{
								Name = "image.jpg",
								ContentType = "image/jpeg",
								Stream = memoryStream
							});
							dictionary.Add("oem", RegistryManager.Instance.Oem);
							dictionary.Add("guid", RegistryManager.Instance.UserGuid);
							dictionary.Add("prod_ver", RegistryManager.Instance.ClientVersion);
							string text2 = Convert.ToBase64String(memoryStream.ToArray());
							text2 = text2 + RegistryManager.Instance.UserGuid + "BstTranslate";
							_MD5 md = new _MD5
							{
								Value = text2
							};
							dictionary.Add("token", md.FingerPrint);
							string text3 = string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[]
							{
								RegistryManager.Instance.Host,
								"/translate/postimage"
							});
							if (!string.IsNullOrEmpty(RegistryManager.Instance.TargetLocaleUrl))
							{
								text3 = RegistryManager.Instance.TargetLocaleUrl;
							}
							string text4 = string.Empty;
							byte[] dataArray = null;
							try
							{
								text4 = BstHttpClient.PostMultipart(text3, dictionary, out dataArray);
							}
							catch (Exception ex)
							{
								Logger.Error("error while downloading translated image.." + ex.ToString());
								text4 = "error";
							}
							if (text4.Contains("error"))
							{
								this.Dispatcher.Invoke(new Action(delegate
								{
									this.mLoadingImage.Visibility = Visibility.Collapsed;
									this.mBootText.Text = LocaleStrings.GetLocalizedString("STRING_SOME_ERROR_OCCURED", "");
								}), new object[0]);
							}
							else
							{
								this.Dispatcher.Invoke(new Action(delegate
								{
									BitmapImage bitmapImage = ImageUtils.ByteArrayToImage(dataArray);
									this.mFrontEndImage.Source = bitmapImage;
									this.mFrontEndImage.ReloadImages();
									this.mFrontEndImage.Visibility = Visibility.Visible;
									this.mTopBar.Visibility = Visibility.Visible;
									this.mLoadingImage.Visibility = Visibility.Collapsed;
									this.mBootText.Visibility = Visibility.Collapsed;
								}), new object[0]);
							}
						}
						catch (Exception ex2)
						{
							string text5 = "Error in GetTranslateImage ";
							Exception ex3 = ex2;
							Logger.Error(text5 + ((ex3 != null) ? ex3.ToString() : null));
							this.Dispatcher.Invoke(new Action(delegate
							{
								this.mLoadingImage.Visibility = Visibility.Collapsed;
								this.mBootText.Text = LocaleStrings.GetLocalizedString("STRING_SOME_ERROR_OCCURED", "");
							}), new object[0]);
						}
					}
				})
				{
					IsBackground = true
				};
				this.httpBackGroundThread.Start();
			}
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x000364A0 File Offset: 0x000346A0
		public bool Close()
		{
			try
			{
				ImageTranslateControl.Instance = null;
				Thread thread = this.httpBackGroundThread;
				if (thread != null)
				{
					thread.Abort();
				}
				MainWindow parentWindow = this.ParentWindow;
				if (parentWindow != null)
				{
					parentWindow.HideDimOverlay();
				}
				return true;
			}
			catch (Exception ex)
			{
				Logger.Error("Exception while trying to close imagetranslateontrol from dimoverlay " + ex.ToString());
			}
			return false;
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x000082E4 File Offset: 0x000064E4
		private void UserControl_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Key == Key.Escape)
			{
				this.Close();
			}
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x000082F7 File Offset: 0x000064F7
		private void CloseButton_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.Close();
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x060009AD RID: 2477 RVA: 0x00005AFB File Offset: 0x00003CFB
		// (set) Token: 0x060009AE RID: 2478 RVA: 0x000047D2 File Offset: 0x000029D2
		bool IDimOverlayControl.IsCloseOnOverLayClick
		{
			get
			{
				return true;
			}
			set
			{
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x060009AF RID: 2479 RVA: 0x00008300 File Offset: 0x00006500
		// (set) Token: 0x060009B0 RID: 2480 RVA: 0x00008308 File Offset: 0x00006508
		public bool ShowControlInSeparateWindow { get; set; } = true;

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x060009B1 RID: 2481 RVA: 0x00008311 File Offset: 0x00006511
		// (set) Token: 0x060009B2 RID: 2482 RVA: 0x00008319 File Offset: 0x00006519
		public bool ShowTransparentWindow { get; set; } = true;

		// Token: 0x060009B3 RID: 2483 RVA: 0x00008322 File Offset: 0x00006522
		bool IDimOverlayControl.Close()
		{
			this.Close();
			return true;
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x00004821 File Offset: 0x00002A21
		bool IDimOverlayControl.Show()
		{
			base.Visibility = Visibility.Visible;
			return true;
		}

		// Token: 0x0400059B RID: 1435
		private MainWindow ParentWindow;

		// Token: 0x0400059C RID: 1436
		private Thread httpBackGroundThread;
	}
}

