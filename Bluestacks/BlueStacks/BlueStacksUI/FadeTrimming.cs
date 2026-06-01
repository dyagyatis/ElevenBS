using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000133 RID: 307
	public static class FadeTrimming
	{
		// Token: 0x06000C61 RID: 3169 RVA: 0x00009E40 File Offset: 0x00008040
		public static bool GetIsEnabled(DependencyObject obj)
		{
			return (bool)((obj != null) ? obj.GetValue(FadeTrimming.IsEnabledProperty) : null);
		}

		// Token: 0x06000C62 RID: 3170 RVA: 0x00009E58 File Offset: 0x00008058
		public static void SetIsEnabled(DependencyObject obj, bool value)
		{
			if (obj != null)
			{
				obj.SetValue(FadeTrimming.IsEnabledProperty, value);
			}
		}

		// Token: 0x06000C63 RID: 3171 RVA: 0x00009E6E File Offset: 0x0000806E
		public static void SetIsVerticalFadingEnabled(DependencyObject obj, bool value)
		{
			if (obj != null)
			{
				obj.SetValue(FadeTrimming.IsVerticalFadingEnabledProperty, value);
			}
		}

		// Token: 0x06000C64 RID: 3172 RVA: 0x00009E84 File Offset: 0x00008084
		private static FadeTrimming.Fader GetFader(DependencyObject obj)
		{
			return (FadeTrimming.Fader)obj.GetValue(FadeTrimming.FaderProperty);
		}

		// Token: 0x06000C65 RID: 3173 RVA: 0x00009E96 File Offset: 0x00008096
		private static void SetFader(DependencyObject obj, FadeTrimming.Fader value)
		{
			obj.SetValue(FadeTrimming.FaderProperty, value);
		}

		// Token: 0x06000C66 RID: 3174 RVA: 0x00044FF8 File Offset: 0x000431F8
		private static void HandleVerticalFadingEnabled(DependencyObject source, DependencyPropertyChangedEventArgs e)
		{
			TextBlock textBlock = source as TextBlock;
			if (textBlock != null)
			{
				FadeTrimming.Fader fader = FadeTrimming.GetFader(textBlock);
				if (fader != null)
				{
					fader.ToggleVerticalFading((bool)e.NewValue);
				}
			}
		}

		// Token: 0x06000C67 RID: 3175 RVA: 0x0004502C File Offset: 0x0004322C
		private static void HandleIsEnabledChanged(DependencyObject source, DependencyPropertyChangedEventArgs e)
		{
			TextBlock textBlock = source as TextBlock;
			if (textBlock != null)
			{
				if ((bool)e.OldValue)
				{
					FadeTrimming.Fader fader = FadeTrimming.GetFader(textBlock);
					if (fader != null)
					{
						fader.Detach();
						FadeTrimming.SetFader(textBlock, null);
					}
					textBlock.Loaded -= FadeTrimming.HandleTextBlockLoaded;
					textBlock.Unloaded -= FadeTrimming.HandleTextBlockUnloaded;
				}
				if ((bool)e.NewValue)
				{
					textBlock.Loaded += FadeTrimming.HandleTextBlockLoaded;
					textBlock.Unloaded += FadeTrimming.HandleTextBlockUnloaded;
					FadeTrimming.Fader fader2 = new FadeTrimming.Fader(textBlock);
					FadeTrimming.SetFader(textBlock, fader2);
					fader2.Attach();
				}
			}
		}

		// Token: 0x06000C68 RID: 3176 RVA: 0x000450D8 File Offset: 0x000432D8
		private static void HandleTextBlockUnloaded(object sender, RoutedEventArgs e)
		{
			DependencyObject dependencyObject = sender as DependencyObject;
			if (dependencyObject != null)
			{
				FadeTrimming.Fader fader = FadeTrimming.GetFader(dependencyObject);
				if (fader != null)
				{
					fader.Detach();
				}
			}
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x00045100 File Offset: 0x00043300
		private static void HandleTextBlockLoaded(object sender, RoutedEventArgs e)
		{
			DependencyObject dependencyObject = sender as DependencyObject;
			if (dependencyObject != null)
			{
				FadeTrimming.Fader fader = FadeTrimming.GetFader(dependencyObject);
				if (fader != null)
				{
					fader.Attach();
				}
			}
		}

		// Token: 0x06000C6A RID: 3178 RVA: 0x00045128 File Offset: 0x00043328
		private static bool HorizontalBrushNeedsUpdating(LinearGradientBrush brush, double visibleWidth)
		{
			return brush.EndPoint.X < visibleWidth - 1E-05 || brush.EndPoint.X > visibleWidth + 1E-05;
		}

		// Token: 0x06000C6B RID: 3179 RVA: 0x00045170 File Offset: 0x00043370
		private static bool VerticalBrushNeedsUpdating(LinearGradientBrush brush, double visibleHeight)
		{
			return brush.EndPoint.Y < visibleHeight - 1E-05 || brush.EndPoint.Y > visibleHeight + 1E-05;
		}

		// Token: 0x040007A0 RID: 1952
		private const double Epsilon = 1E-05;

		// Token: 0x040007A1 RID: 1953
		private const double FadeWidth = 10.0;

		// Token: 0x040007A2 RID: 1954
		private const double FadeHeight = 20.0;

		// Token: 0x040007A3 RID: 1955
		public static readonly DependencyProperty IsEnabledProperty = DependencyProperty.RegisterAttached("IsEnabled", typeof(bool), typeof(FadeTrimming), new PropertyMetadata(false, new PropertyChangedCallback(FadeTrimming.HandleIsEnabledChanged)));

		// Token: 0x040007A4 RID: 1956
		private static readonly DependencyProperty FaderProperty = DependencyProperty.RegisterAttached("Fader", typeof(FadeTrimming.Fader), typeof(FadeTrimming), new PropertyMetadata(null));

		// Token: 0x040007A5 RID: 1957
		public static readonly DependencyProperty IsVerticalFadingEnabledProperty = DependencyProperty.RegisterAttached("IsVerticalFadingEnabledProperty", typeof(bool), typeof(FadeTrimming), new PropertyMetadata(false, new PropertyChangedCallback(FadeTrimming.HandleVerticalFadingEnabled)));

		// Token: 0x02000134 RID: 308
		private class Fader
		{
			// Token: 0x06000C6D RID: 3181 RVA: 0x00009EA4 File Offset: 0x000080A4
			public Fader(TextBlock textBlock)
			{
				this._textBlock = textBlock;
			}

			// Token: 0x06000C6E RID: 3182 RVA: 0x00045264 File Offset: 0x00043464
			public void Attach()
			{
				FrameworkElement frameworkElement = VisualTreeHelper.GetParent(this._textBlock) as FrameworkElement;
				if (frameworkElement != null && !this._isAttached)
				{
					frameworkElement.SizeChanged += new SizeChangedEventHandler(this.UpdateForegroundBrush);
					this._textBlock.SizeChanged += new SizeChangedEventHandler(this.UpdateForegroundBrush);
					this._opacityMask = this._textBlock.OpacityMask;
					if (this._verticalFadingEnabled || this._textBlock.TextWrapping == TextWrapping.NoWrap)
					{
						this._textBlock.TextTrimming = TextTrimming.None;
					}
					this.UpdateForegroundBrush(this._textBlock, EventArgs.Empty);
					this._isAttached = true;
				}
			}

			// Token: 0x06000C6F RID: 3183 RVA: 0x00045304 File Offset: 0x00043504
			public void Detach()
			{
				this._textBlock.SizeChanged -= new SizeChangedEventHandler(this.UpdateForegroundBrush);
				FrameworkElement frameworkElement = VisualTreeHelper.GetParent(this._textBlock) as FrameworkElement;
				if (frameworkElement != null)
				{
					frameworkElement.SizeChanged -= new SizeChangedEventHandler(this.UpdateForegroundBrush);
				}
				this._textBlock.OpacityMask = this._opacityMask;
				this._isAttached = false;
			}

			// Token: 0x06000C70 RID: 3184 RVA: 0x00009EB3 File Offset: 0x000080B3
			public void ToggleVerticalFading(bool newValue)
			{
				this._verticalFadingEnabled = newValue;
				this.UpdateForegroundBrush(this._textBlock, EventArgs.Empty);
			}

			// Token: 0x06000C71 RID: 3185 RVA: 0x00045368 File Offset: 0x00043568
			private void UpdateForegroundBrush(object sender, EventArgs e)
			{
				Geometry layoutClip = LayoutInformation.GetLayoutClip(this._textBlock);
				bool flag = layoutClip != null && ((this._textBlock.TextWrapping == TextWrapping.NoWrap && layoutClip.Bounds.Width > 0.0 && layoutClip.Bounds.Width < this._textBlock.ActualWidth) || (this._verticalFadingEnabled && this._textBlock.TextWrapping == TextWrapping.Wrap && layoutClip.Bounds.Height > 0.0 && layoutClip.Bounds.Height < this._textBlock.ActualHeight));
				if (this._isClipped && !flag)
				{
					this._textBlock.OpacityMask = this._opacityMask;
					this._brush = null;
					this._isClipped = false;
				}
				if (flag)
				{
					double width = layoutClip.Bounds.Width;
					double height = layoutClip.Bounds.Height;
					bool flag2 = this._textBlock.TextWrapping == TextWrapping.Wrap;
					if (this._brush == null)
					{
						this._brush = (flag2 ? this.GetVerticalClipBrush(height) : this.GetHorizontalClipBrush(width));
						this._textBlock.OpacityMask = this._brush;
					}
					else if (flag2 && FadeTrimming.VerticalBrushNeedsUpdating(this._brush, height))
					{
						this._brush.EndPoint = new Point(0.0, height);
						this._brush.GradientStops[1].Offset = (height - 20.0) / height;
					}
					else if (!flag2 && FadeTrimming.HorizontalBrushNeedsUpdating(this._brush, width))
					{
						this._brush.EndPoint = new Point(width, 0.0);
						this._brush.GradientStops[1].Offset = (width - 10.0) / width;
					}
					this._isClipped = true;
				}
			}

			// Token: 0x06000C72 RID: 3186 RVA: 0x00045560 File Offset: 0x00043760
			private LinearGradientBrush GetHorizontalClipBrush(double visibleWidth)
			{
				return new LinearGradientBrush
				{
					MappingMode = BrushMappingMode.Absolute,
					StartPoint = new Point(0.0, 0.0),
					EndPoint = new Point(visibleWidth, 0.0),
					GradientStops = 
					{
						new GradientStop
						{
							Color = Colors.Black,
							Offset = 0.0
						},
						new GradientStop
						{
							Color = Colors.Black,
							Offset = (visibleWidth - 10.0) / visibleWidth
						},
						new GradientStop
						{
							Color = Colors.Transparent,
							Offset = 1.0
						}
					}
				};
			}

			// Token: 0x06000C73 RID: 3187 RVA: 0x00045630 File Offset: 0x00043830
			private LinearGradientBrush GetVerticalClipBrush(double visibleHeight)
			{
				return new LinearGradientBrush
				{
					MappingMode = BrushMappingMode.Absolute,
					StartPoint = new Point(0.0, 0.0),
					EndPoint = new Point(0.0, visibleHeight),
					GradientStops = 
					{
						new GradientStop
						{
							Color = Colors.Black,
							Offset = 0.0
						},
						new GradientStop
						{
							Color = Colors.Black,
							Offset = (visibleHeight - 20.0) / visibleHeight
						},
						new GradientStop
						{
							Color = Colors.Transparent,
							Offset = 1.0
						}
					}
				};
			}

			// Token: 0x040007A6 RID: 1958
			private readonly TextBlock _textBlock;

			// Token: 0x040007A7 RID: 1959
			private bool _isAttached;

			// Token: 0x040007A8 RID: 1960
			private LinearGradientBrush _brush;

			// Token: 0x040007A9 RID: 1961
			private Brush _opacityMask;

			// Token: 0x040007AA RID: 1962
			private bool _isClipped;

			// Token: 0x040007AB RID: 1963
			private bool _verticalFadingEnabled;
		}
	}
}
