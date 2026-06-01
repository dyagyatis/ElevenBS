using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using BlueStacks.Common;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000125 RID: 293
	public partial class SlideShowControl : global::System.Windows.Controls.UserControl, IDisposable
	{
		// Token: 0x06000BCD RID: 3021 RVA: 0x000097CA File Offset: 0x000079CA
		public SlideShowControl()
		{
			this.InitializeComponent();
			this.image1_MouseEnter(null, null);
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x00042108 File Offset: 0x00040308
		internal void AddOrUpdateSlide(SlideShowControl.SlideShowContext slideContext)
		{
			if (this.mSlideShowDict.ContainsKey(slideContext.Key))
			{
				this.mSlideShowDict[slideContext.Key] = slideContext;
				return;
			}
			this.mSlideShowDict.Add((slideContext.Key == 0) ? this.mSlideShowDict.Count : slideContext.Key, slideContext);
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000BCF RID: 3023 RVA: 0x000097EB File Offset: 0x000079EB
		// (set) Token: 0x06000BD0 RID: 3024 RVA: 0x000097FD File Offset: 0x000079FD
		public global::System.Windows.HorizontalAlignment TextHorizontalAlignment
		{
			get
			{
				return (global::System.Windows.HorizontalAlignment)base.GetValue(SlideShowControl.TextHorizontalAlignmentProperty);
			}
			set
			{
				base.SetValue(SlideShowControl.TextHorizontalAlignmentProperty, value);
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000BD1 RID: 3025 RVA: 0x00009810 File Offset: 0x00007A10
		// (set) Token: 0x06000BD2 RID: 3026 RVA: 0x00009822 File Offset: 0x00007A22
		public VerticalAlignment TextVerticalAlignment
		{
			get
			{
				return (VerticalAlignment)base.GetValue(SlideShowControl.TextVerticalAlignmentProperty);
			}
			set
			{
				base.SetValue(SlideShowControl.TextVerticalAlignmentProperty, value);
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000BD3 RID: 3027 RVA: 0x00009835 File Offset: 0x00007A35
		// (set) Token: 0x06000BD4 RID: 3028 RVA: 0x00009847 File Offset: 0x00007A47
		public string ImagesFolderPath
		{
			get
			{
				return (string)base.GetValue(SlideShowControl.ImagesFolderPathProperty);
			}
			set
			{
				base.SetValue(SlideShowControl.ImagesFolderPathProperty, value);
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000BD5 RID: 3029 RVA: 0x00009855 File Offset: 0x00007A55
		// (set) Token: 0x06000BD6 RID: 3030 RVA: 0x00009867 File Offset: 0x00007A67
		public bool IsArrowVisible
		{
			get
			{
				return (bool)base.GetValue(SlideShowControl.IsArrowVisibleProperty);
			}
			set
			{
				base.SetValue(SlideShowControl.IsArrowVisibleProperty, value);
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000BD7 RID: 3031 RVA: 0x0000987A File Offset: 0x00007A7A
		// (set) Token: 0x06000BD8 RID: 3032 RVA: 0x0000988C File Offset: 0x00007A8C
		public bool HideArrowOnLeave
		{
			get
			{
				return (bool)base.GetValue(SlideShowControl.HideArrowOnLeaveProperty);
			}
			set
			{
				base.SetValue(SlideShowControl.HideArrowOnLeaveProperty, value);
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000BD9 RID: 3033 RVA: 0x0000989F File Offset: 0x00007A9F
		// (set) Token: 0x06000BDA RID: 3034 RVA: 0x000098B1 File Offset: 0x00007AB1
		public bool IsAutoPlay
		{
			get
			{
				return (bool)base.GetValue(SlideShowControl.IsAutoPlayProperty);
			}
			set
			{
				base.SetValue(SlideShowControl.IsAutoPlayProperty, value);
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000BDB RID: 3035 RVA: 0x000098C4 File Offset: 0x00007AC4
		// (set) Token: 0x06000BDC RID: 3036 RVA: 0x000098D6 File Offset: 0x00007AD6
		public int SlideDelay
		{
			get
			{
				return (int)base.GetValue(SlideShowControl.SlideDelayProperty);
			}
			set
			{
				base.SetValue(SlideShowControl.SlideDelayProperty, value);
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000BDD RID: 3037 RVA: 0x000098E9 File Offset: 0x00007AE9
		// (set) Token: 0x06000BDE RID: 3038 RVA: 0x000098FB File Offset: 0x00007AFB
		public SlideShowControl.SlideAnimationType TransitionType
		{
			get
			{
				return (SlideShowControl.SlideAnimationType)base.GetValue(SlideShowControl.TransitionTypeProperty);
			}
			set
			{
				base.SetValue(SlideShowControl.TransitionTypeProperty, value);
			}
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x0000990E File Offset: 0x00007B0E
		internal void PlaySlideShow()
		{
			this.IsAutoPlay = true;
			this.SlideShowLoop(false);
			this.StartImageTransition(this._slide + 1);
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x0000992C File Offset: 0x00007B2C
		internal void StopSlideShow()
		{
			this.IsAutoPlay = false;
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x00042164 File Offset: 0x00040364
		internal void LoadImagesFromFolder(string folderPath)
		{
			if (!Path.IsPathRooted(folderPath))
			{
				folderPath = Path.Combine(CustomPictureBox.AssetsDir, folderPath);
			}
			if (Directory.Exists(folderPath))
			{
				try
				{
					string text = Path.Combine(folderPath, "slides.json");
					if (File.Exists(text))
					{
						IEnumerable<SlideShowControl.SlideShowContext> enumerable = JObject.Parse(File.ReadAllText(text)).ToObject<IEnumerable<SlideShowControl.SlideShowContext>>();
						if (enumerable != null)
						{
							foreach (SlideShowControl.SlideShowContext slideShowContext in enumerable)
							{
								if (!string.IsNullOrEmpty(slideShowContext.Description))
								{
									slideShowContext.Description = LocaleStrings.GetLocalizedString(slideShowContext.Description, "");
								}
								this.AddOrUpdateSlide(slideShowContext);
							}
						}
					}
				}
				catch (Exception ex)
				{
					Logger.Error("Error while trying to read slides.json from " + folderPath + "." + ex.ToString());
					this.mSlideShowDict.Clear();
				}
				if (this.mSlideShowDict.Count == 0)
				{
					FileInfo[] files = new DirectoryInfo(folderPath).GetFiles();
					int num = 0;
					for (int i = 0; i < files.Length; i++)
					{
						if (SlideShowControl.ValidImageExtensions.Contains(files[i].Extension, StringComparer.InvariantCultureIgnoreCase))
						{
							this.AddOrUpdateSlide(new SlideShowControl.SlideShowContext
							{
								Key = num,
								ImageName = files[i].FullName
							});
							num++;
						}
					}
				}
				this.StartImageTransition(0);
			}
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x000422CC File Offset: 0x000404CC
		private void SlideShowLoop(bool forceStart = false)
		{
			if (forceStart && this.timer != null)
			{
				this.timer.Enabled = false;
			}
			if (this.timer != null && !this.timer.Enabled)
			{
				this.timer.Dispose();
			}
			if (this.IsAutoPlay && this.mSlideShowDict.Count > 1)
			{
				this.timer = new Timer
				{
					Interval = this.SlideDelay * 1000
				};
				this.timer.Tick += this.Timer_Tick;
				this.timer.Start();
			}
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x00042368 File Offset: 0x00040568
		private void Timer_Tick(object sender, EventArgs e)
		{
			if (this.timer.Enabled && this.IsAutoPlay && this.mSlideShowDict.Count > 1 && sender == this.timer)
			{
				this.StartImageTransition(this._slide + 1);
				return;
			}
			((Timer)sender).Enabled = false;
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x000423BC File Offset: 0x000405BC
		private void StartImageTransition(int i)
		{
			if (this.mSlideShowDict.Count > 0)
			{
				if (this._slide == i)
				{
					this.image1.ImageName = this.mSlideShowDict[this._slide].ImageName;
					this.SlideshowName.Text = this.mSlideShowDict[this._slide].Description;
					this.SlideShowLoop(false);
					return;
				}
				if (i >= this.mSlideShowDict.Count)
				{
					this.UnloadImage(0);
					return;
				}
				if (i < 0)
				{
					this.UnloadImage(this.mSlideShowDict.Count - 1);
					return;
				}
				this.UnloadImage(i);
			}
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x00042464 File Offset: 0x00040664
		private void UnloadImage(int imageToShow)
		{
			Storyboard storyboard = (base.Resources[string.Format(CultureInfo.InvariantCulture, "{0}Out", new object[] { this.TransitionType.ToString() })] as Storyboard).Clone();
			storyboard.Completed += delegate(object o, EventArgs e)
			{
				this.image1.ImageName = this.mSlideShowDict[imageToShow].ImageName;
				this.LoadImage(imageToShow);
			};
			Storyboard.SetTarget(storyboard, this.SlideshowGrid);
			storyboard.Begin();
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x000424EC File Offset: 0x000406EC
		private void LoadImage(int imageToShow)
		{
			this._slide = imageToShow;
			this.SlideshowName.Text = this.mSlideShowDict[imageToShow].Description;
			Storyboard storyboard = base.Resources[string.Format(CultureInfo.InvariantCulture, "{0}In", new object[] { this.TransitionType.ToString() })] as Storyboard;
			Storyboard.SetTarget(storyboard, this.SlideshowGrid);
			storyboard.Begin();
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x00009935 File Offset: 0x00007B35
		private void mPrevBtn_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.SlideShowLoop(true);
			this.StartImageTransition(this._slide - 1);
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x0000994C File Offset: 0x00007B4C
		private void mNextBtn_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			this.SlideShowLoop(true);
			this.StartImageTransition(this._slide + 1);
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x00009963 File Offset: 0x00007B63
		private void SlideShowControl_Loaded(object sender, RoutedEventArgs e)
		{
			if (!string.IsNullOrEmpty(this.ImagesFolderPath))
			{
				this.LoadImagesFromFolder(this.ImagesFolderPath);
			}
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x0004256C File Offset: 0x0004076C
		private void image1_MouseEnter(object sender, global::System.Windows.Input.MouseEventArgs e)
		{
			if (!this.IsArrowVisible || this.mSlideShowDict.Count < 2)
			{
				this.image1_MouseLeave(sender, e);
				return;
			}
			if (!this.HideArrowOnLeave)
			{
				return;
			}
			if (this.image1.IsMouseOver)
			{
				this.mPrevBtn.Visibility = Visibility.Visible;
				this.mNextBtn.Visibility = Visibility.Visible;
				return;
			}
			this.image1_MouseLeave(sender, e);
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x000425D0 File Offset: 0x000407D0
		private void image1_MouseLeave(object sender, global::System.Windows.Input.MouseEventArgs e)
		{
			if (!this.IsArrowVisible || this.mSlideShowDict.Count < 2)
			{
				this.mPrevBtn.Visibility = Visibility.Hidden;
				this.mNextBtn.Visibility = Visibility.Hidden;
				return;
			}
			if (!this.HideArrowOnLeave)
			{
				return;
			}
			if (!this.mPrevBtn.IsMouseOver && !this.mNextBtn.IsMouseOver && !this.image1.IsMouseOver)
			{
				this.mPrevBtn.Visibility = Visibility.Hidden;
				this.mNextBtn.Visibility = Visibility.Hidden;
			}
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x0000997E File Offset: 0x00007B7E
		protected virtual void Dispose(bool disposing)
		{
			if (!this.disposedValue)
			{
				if (this.timer != null)
				{
					this.timer.Tick += this.Timer_Tick;
					this.timer.Dispose();
				}
				this.disposedValue = true;
			}
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x00042654 File Offset: 0x00040854
		~SlideShowControl()
		{
			this.Dispose(false);
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x000099BB File Offset: 0x00007BBB
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0400073C RID: 1852
		private SortedDictionary<int, SlideShowControl.SlideShowContext> mSlideShowDict = new SortedDictionary<int, SlideShowControl.SlideShowContext>();

		// Token: 0x0400073D RID: 1853
		private static string[] ValidImageExtensions = new string[] { ".png", ".jpg", ".jpeg", ".bmp", ".gif" };

		// Token: 0x0400073E RID: 1854
		public static readonly DependencyProperty TransitionTypeProperty = DependencyProperty.Register("TransitionType", typeof(SlideShowControl.SlideAnimationType), typeof(SlideShowControl), new PropertyMetadata(SlideShowControl.SlideAnimationType.Fade));

		// Token: 0x0400073F RID: 1855
		public static readonly DependencyProperty TextVerticalAlignmentProperty = DependencyProperty.Register("TextVerticalAlignment", typeof(VerticalAlignment), typeof(SlideShowControl), new PropertyMetadata(VerticalAlignment.Bottom));

		// Token: 0x04000740 RID: 1856
		public static readonly DependencyProperty TextHorizontalAlignmentProperty = DependencyProperty.Register("TextHorizontalAlignment", typeof(global::System.Windows.HorizontalAlignment), typeof(SlideShowControl), new PropertyMetadata(global::System.Windows.HorizontalAlignment.Center));

		// Token: 0x04000741 RID: 1857
		public static readonly DependencyProperty IsAutoPlayProperty = DependencyProperty.Register("IsAutoPlay", typeof(bool), typeof(SlideShowControl), new PropertyMetadata(false));

		// Token: 0x04000742 RID: 1858
		public static readonly DependencyProperty HideArrowOnLeaveProperty = DependencyProperty.Register("HideArrowOnLeave", typeof(bool), typeof(SlideShowControl), new PropertyMetadata(true));

		// Token: 0x04000743 RID: 1859
		public static readonly DependencyProperty IsArrowVisibleProperty = DependencyProperty.Register("IsArrowVisible", typeof(bool), typeof(SlideShowControl), new PropertyMetadata(true));

		// Token: 0x04000744 RID: 1860
		public static readonly DependencyProperty SlideDelayProperty = DependencyProperty.Register("SlideDelay", typeof(int), typeof(SlideShowControl), new PropertyMetadata(5));

		// Token: 0x04000745 RID: 1861
		public static readonly DependencyProperty ImagesFolderPathProperty = DependencyProperty.Register("ImagesFolderPath", typeof(string), typeof(SlideShowControl), new PropertyMetadata(""));

		// Token: 0x04000746 RID: 1862
		private int _slide;

		// Token: 0x04000747 RID: 1863
		private Timer timer;

		// Token: 0x04000748 RID: 1864
		private bool disposedValue;

		// Token: 0x02000126 RID: 294
		[JsonObject(MemberSerialization.OptIn)]
		internal class SlideShowContext
		{
			// Token: 0x04000750 RID: 1872
			[JsonProperty("key")]
			internal int Key;

			// Token: 0x04000751 RID: 1873
			[JsonProperty("imagename")]
			internal string ImageName;

			// Token: 0x04000752 RID: 1874
			[JsonProperty("description")]
			internal string Description;
		}

		// Token: 0x02000127 RID: 295
		public enum SlideAnimationType
		{
			// Token: 0x04000754 RID: 1876
			Fade,
			// Token: 0x04000755 RID: 1877
			Slide
		}
	}
}
