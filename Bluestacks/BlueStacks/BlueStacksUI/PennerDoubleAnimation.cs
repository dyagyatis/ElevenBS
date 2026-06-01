using System;
using System.ComponentModel;
using System.Reflection;
using System.Windows;
using System.Windows.Media.Animation;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x020001C7 RID: 455
	public class PennerDoubleAnimation : DoubleAnimationBase
	{
		// Token: 0x0600121D RID: 4637 RVA: 0x0000D00B File Offset: 0x0000B20B
		public PennerDoubleAnimation()
		{
		}

		// Token: 0x0600121E RID: 4638 RVA: 0x0000D013 File Offset: 0x0000B213
		public PennerDoubleAnimation(PennerDoubleAnimation.Equations type, double from, double to)
		{
			this.Equation = type;
			this.From = from;
			this.To = to;
		}

		// Token: 0x0600121F RID: 4639 RVA: 0x0000D030 File Offset: 0x0000B230
		public PennerDoubleAnimation(PennerDoubleAnimation.Equations type, double from, double to, Duration duration)
		{
			this.Equation = type;
			this.From = from;
			this.To = to;
			base.Duration = duration;
		}

		// Token: 0x06001220 RID: 4640 RVA: 0x00070194 File Offset: 0x0006E394
		protected override double GetCurrentValueCore(double startValue, double targetValue, AnimationClock clock)
		{
			double num;
			try
			{
				object[] array = new object[]
				{
					(clock != null) ? new double?(clock.CurrentTime.Value.TotalSeconds) : null,
					this.From,
					this.To - this.From,
					base.Duration.TimeSpan.TotalSeconds
				};
				num = (double)this._EasingMethod.Invoke(this, array);
			}
			catch
			{
				num = this.From;
			}
			return num;
		}

		// Token: 0x06001221 RID: 4641 RVA: 0x0000D055 File Offset: 0x0000B255
		protected override Freezable CreateInstanceCore()
		{
			return new PennerDoubleAnimation();
		}

		// Token: 0x06001222 RID: 4642 RVA: 0x0000D05C File Offset: 0x0000B25C
		public static double Linear(double t, double b, double c, double d)
		{
			return c * t / d + b;
		}

		// Token: 0x06001223 RID: 4643 RVA: 0x0000D065 File Offset: 0x0000B265
		public static double ExpoEaseOut(double t, double b, double c, double d)
		{
			if (t != d)
			{
				return c * (-Math.Pow(2.0, -10.0 * t / d) + 1.0) + b;
			}
			return b + c;
		}

		// Token: 0x06001224 RID: 4644 RVA: 0x0000D099 File Offset: 0x0000B299
		public static double ExpoEaseIn(double t, double b, double c, double d)
		{
			if (t != 0.0)
			{
				return c * Math.Pow(2.0, 10.0 * (t / d - 1.0)) + b;
			}
			return b;
		}

		// Token: 0x06001225 RID: 4645 RVA: 0x00070250 File Offset: 0x0006E450
		public static double ExpoEaseInOut(double t, double b, double c, double d)
		{
			if (t == 0.0)
			{
				return b;
			}
			if (t == d)
			{
				return b + c;
			}
			if ((t /= d / 2.0) < 1.0)
			{
				return c / 2.0 * Math.Pow(2.0, 10.0 * (t - 1.0)) + b;
			}
			return c / 2.0 * (-Math.Pow(2.0, -10.0 * (t -= 1.0)) + 2.0) + b;
		}

		// Token: 0x06001226 RID: 4646 RVA: 0x00070300 File Offset: 0x0006E500
		public static double ExpoEaseOutIn(double t, double b, double c, double d)
		{
			if (t < d / 2.0)
			{
				return PennerDoubleAnimation.ExpoEaseOut(t * 2.0, b, c / 2.0, d);
			}
			return PennerDoubleAnimation.ExpoEaseIn(t * 2.0 - d, b + c / 2.0, c / 2.0, d);
		}

		// Token: 0x06001227 RID: 4647 RVA: 0x0000D0D2 File Offset: 0x0000B2D2
		public static double CircEaseOut(double t, double b, double c, double d)
		{
			return c * Math.Sqrt(1.0 - (t = t / d - 1.0) * t) + b;
		}

		// Token: 0x06001228 RID: 4648 RVA: 0x0000D0F9 File Offset: 0x0000B2F9
		public static double CircEaseIn(double t, double b, double c, double d)
		{
			return -c * (Math.Sqrt(1.0 - (t /= d) * t) - 1.0) + b;
		}

		// Token: 0x06001229 RID: 4649 RVA: 0x00070364 File Offset: 0x0006E564
		public static double CircEaseInOut(double t, double b, double c, double d)
		{
			if ((t /= d / 2.0) < 1.0)
			{
				return -c / 2.0 * (Math.Sqrt(1.0 - t * t) - 1.0) + b;
			}
			return c / 2.0 * (Math.Sqrt(1.0 - (t -= 2.0) * t) + 1.0) + b;
		}

		// Token: 0x0600122A RID: 4650 RVA: 0x000703F0 File Offset: 0x0006E5F0
		public static double CircEaseOutIn(double t, double b, double c, double d)
		{
			if (t < d / 2.0)
			{
				return PennerDoubleAnimation.CircEaseOut(t * 2.0, b, c / 2.0, d);
			}
			return PennerDoubleAnimation.CircEaseIn(t * 2.0 - d, b + c / 2.0, c / 2.0, d);
		}

		// Token: 0x0600122B RID: 4651 RVA: 0x0000D121 File Offset: 0x0000B321
		public static double QuadEaseOut(double t, double b, double c, double d)
		{
			return -c * (t /= d) * (t - 2.0) + b;
		}

		// Token: 0x0600122C RID: 4652 RVA: 0x0000D13A File Offset: 0x0000B33A
		public static double QuadEaseIn(double t, double b, double c, double d)
		{
			return c * (t /= d) * t + b;
		}

		// Token: 0x0600122D RID: 4653 RVA: 0x00070454 File Offset: 0x0006E654
		public static double QuadEaseInOut(double t, double b, double c, double d)
		{
			if ((t /= d / 2.0) < 1.0)
			{
				return c / 2.0 * t * t + b;
			}
			return -c / 2.0 * ((t -= 1.0) * (t - 2.0) - 1.0) + b;
		}

		// Token: 0x0600122E RID: 4654 RVA: 0x000704C4 File Offset: 0x0006E6C4
		public static double QuadEaseOutIn(double t, double b, double c, double d)
		{
			if (t < d / 2.0)
			{
				return PennerDoubleAnimation.QuadEaseOut(t * 2.0, b, c / 2.0, d);
			}
			return PennerDoubleAnimation.QuadEaseIn(t * 2.0 - d, b + c / 2.0, c / 2.0, d);
		}

		// Token: 0x0600122F RID: 4655 RVA: 0x0000D148 File Offset: 0x0000B348
		public static double SineEaseOut(double t, double b, double c, double d)
		{
			return c * Math.Sin(t / d * 1.5707963267948966) + b;
		}

		// Token: 0x06001230 RID: 4656 RVA: 0x0000D160 File Offset: 0x0000B360
		public static double SineEaseIn(double t, double b, double c, double d)
		{
			return -c * Math.Cos(t / d * 1.5707963267948966) + c + b;
		}

		// Token: 0x06001231 RID: 4657 RVA: 0x00070528 File Offset: 0x0006E728
		public static double SineEaseInOut(double t, double b, double c, double d)
		{
			if ((t /= d / 2.0) < 1.0)
			{
				return c / 2.0 * Math.Sin(3.141592653589793 * t / 2.0) + b;
			}
			return -c / 2.0 * (Math.Cos(3.141592653589793 * (t -= 1.0) / 2.0) - 2.0) + b;
		}

		// Token: 0x06001232 RID: 4658 RVA: 0x000705BC File Offset: 0x0006E7BC
		public static double SineEaseOutIn(double t, double b, double c, double d)
		{
			if (t < d / 2.0)
			{
				return PennerDoubleAnimation.SineEaseOut(t * 2.0, b, c / 2.0, d);
			}
			return PennerDoubleAnimation.SineEaseIn(t * 2.0 - d, b + c / 2.0, c / 2.0, d);
		}

		// Token: 0x06001233 RID: 4659 RVA: 0x0000D17B File Offset: 0x0000B37B
		public static double CubicEaseOut(double t, double b, double c, double d)
		{
			return c * ((t = t / d - 1.0) * t * t + 1.0) + b;
		}

		// Token: 0x06001234 RID: 4660 RVA: 0x0000D19F File Offset: 0x0000B39F
		public static double CubicEaseIn(double t, double b, double c, double d)
		{
			return c * (t /= d) * t * t + b;
		}

		// Token: 0x06001235 RID: 4661 RVA: 0x00070620 File Offset: 0x0006E820
		public static double CubicEaseInOut(double t, double b, double c, double d)
		{
			if ((t /= d / 2.0) < 1.0)
			{
				return c / 2.0 * t * t * t + b;
			}
			return c / 2.0 * ((t -= 2.0) * t * t + 2.0) + b;
		}

		// Token: 0x06001236 RID: 4662 RVA: 0x00070688 File Offset: 0x0006E888
		public static double CubicEaseOutIn(double t, double b, double c, double d)
		{
			if (t < d / 2.0)
			{
				return PennerDoubleAnimation.CubicEaseOut(t * 2.0, b, c / 2.0, d);
			}
			return PennerDoubleAnimation.CubicEaseIn(t * 2.0 - d, b + c / 2.0, c / 2.0, d);
		}

		// Token: 0x06001237 RID: 4663 RVA: 0x0000D1AF File Offset: 0x0000B3AF
		public static double QuartEaseOut(double t, double b, double c, double d)
		{
			return -c * ((t = t / d - 1.0) * t * t * t - 1.0) + b;
		}

		// Token: 0x06001238 RID: 4664 RVA: 0x0000D1D6 File Offset: 0x0000B3D6
		public static double QuartEaseIn(double t, double b, double c, double d)
		{
			return c * (t /= d) * t * t * t + b;
		}

		// Token: 0x06001239 RID: 4665 RVA: 0x000706EC File Offset: 0x0006E8EC
		public static double QuartEaseInOut(double t, double b, double c, double d)
		{
			if ((t /= d / 2.0) < 1.0)
			{
				return c / 2.0 * t * t * t * t + b;
			}
			return -c / 2.0 * ((t -= 2.0) * t * t * t - 2.0) + b;
		}

		// Token: 0x0600123A RID: 4666 RVA: 0x00070758 File Offset: 0x0006E958
		public static double QuartEaseOutIn(double t, double b, double c, double d)
		{
			if (t < d / 2.0)
			{
				return PennerDoubleAnimation.QuartEaseOut(t * 2.0, b, c / 2.0, d);
			}
			return PennerDoubleAnimation.QuartEaseIn(t * 2.0 - d, b + c / 2.0, c / 2.0, d);
		}

		// Token: 0x0600123B RID: 4667 RVA: 0x0000D1E8 File Offset: 0x0000B3E8
		public static double QuintEaseOut(double t, double b, double c, double d)
		{
			return c * ((t = t / d - 1.0) * t * t * t * t + 1.0) + b;
		}

		// Token: 0x0600123C RID: 4668 RVA: 0x0000D210 File Offset: 0x0000B410
		public static double QuintEaseIn(double t, double b, double c, double d)
		{
			return c * (t /= d) * t * t * t * t + b;
		}

		// Token: 0x0600123D RID: 4669 RVA: 0x000707BC File Offset: 0x0006E9BC
		public static double QuintEaseInOut(double t, double b, double c, double d)
		{
			if ((t /= d / 2.0) < 1.0)
			{
				return c / 2.0 * t * t * t * t * t + b;
			}
			return c / 2.0 * ((t -= 2.0) * t * t * t * t + 2.0) + b;
		}

		// Token: 0x0600123E RID: 4670 RVA: 0x0007082C File Offset: 0x0006EA2C
		public static double QuintEaseOutIn(double t, double b, double c, double d)
		{
			if (t < d / 2.0)
			{
				return PennerDoubleAnimation.QuintEaseOut(t * 2.0, b, c / 2.0, d);
			}
			return PennerDoubleAnimation.QuintEaseIn(t * 2.0 - d, b + c / 2.0, c / 2.0, d);
		}

		// Token: 0x0600123F RID: 4671 RVA: 0x00070890 File Offset: 0x0006EA90
		public static double ElasticEaseOut(double t, double b, double c, double d)
		{
			if ((t /= d) == 1.0)
			{
				return b + c;
			}
			double num = d * 0.3;
			double num2 = num / 4.0;
			return c * Math.Pow(2.0, -10.0 * t) * Math.Sin((t * d - num2) * 6.283185307179586 / num) + c + b;
		}

		// Token: 0x06001240 RID: 4672 RVA: 0x00070900 File Offset: 0x0006EB00
		public static double ElasticEaseIn(double t, double b, double c, double d)
		{
			if ((t /= d) == 1.0)
			{
				return b + c;
			}
			double num = d * 0.3;
			double num2 = num / 4.0;
			return -(c * Math.Pow(2.0, 10.0 * (t -= 1.0)) * Math.Sin((t * d - num2) * 6.283185307179586 / num)) + b;
		}

		// Token: 0x06001241 RID: 4673 RVA: 0x0007097C File Offset: 0x0006EB7C
		public static double ElasticEaseInOut(double t, double b, double c, double d)
		{
			if ((t /= d / 2.0) == 2.0)
			{
				return b + c;
			}
			double num = d * 0.44999999999999996;
			double num2 = num / 4.0;
			if (t < 1.0)
			{
				return -0.5 * (c * Math.Pow(2.0, 10.0 * (t -= 1.0)) * Math.Sin((t * d - num2) * 6.283185307179586 / num)) + b;
			}
			return c * Math.Pow(2.0, -10.0 * (t -= 1.0)) * Math.Sin((t * d - num2) * 6.283185307179586 / num) * 0.5 + c + b;
		}

		// Token: 0x06001242 RID: 4674 RVA: 0x00070A68 File Offset: 0x0006EC68
		public static double ElasticEaseOutIn(double t, double b, double c, double d)
		{
			if (t < d / 2.0)
			{
				return PennerDoubleAnimation.ElasticEaseOut(t * 2.0, b, c / 2.0, d);
			}
			return PennerDoubleAnimation.ElasticEaseIn(t * 2.0 - d, b + c / 2.0, c / 2.0, d);
		}

		// Token: 0x06001243 RID: 4675 RVA: 0x00070ACC File Offset: 0x0006ECCC
		public static double BounceEaseOut(double t, double b, double c, double d)
		{
			if ((t /= d) < 0.36363636363636365)
			{
				return c * (7.5625 * t * t) + b;
			}
			if (t < 0.7272727272727273)
			{
				return c * (7.5625 * (t -= 0.5454545454545454) * t + 0.75) + b;
			}
			if (t < 0.9090909090909091)
			{
				return c * (7.5625 * (t -= 0.8181818181818182) * t + 0.9375) + b;
			}
			return c * (7.5625 * (t -= 0.9545454545454546) * t + 0.984375) + b;
		}

		// Token: 0x06001244 RID: 4676 RVA: 0x0000D224 File Offset: 0x0000B424
		public static double BounceEaseIn(double t, double b, double c, double d)
		{
			return c - PennerDoubleAnimation.BounceEaseOut(d - t, 0.0, c, d) + b;
		}

		// Token: 0x06001245 RID: 4677 RVA: 0x00070B90 File Offset: 0x0006ED90
		public static double BounceEaseInOut(double t, double b, double c, double d)
		{
			if (t < d / 2.0)
			{
				return PennerDoubleAnimation.BounceEaseIn(t * 2.0, 0.0, c, d) * 0.5 + b;
			}
			return PennerDoubleAnimation.BounceEaseOut(t * 2.0 - d, 0.0, c, d) * 0.5 + c * 0.5 + b;
		}

		// Token: 0x06001246 RID: 4678 RVA: 0x00070C08 File Offset: 0x0006EE08
		public static double BounceEaseOutIn(double t, double b, double c, double d)
		{
			if (t < d / 2.0)
			{
				return PennerDoubleAnimation.BounceEaseOut(t * 2.0, b, c / 2.0, d);
			}
			return PennerDoubleAnimation.BounceEaseIn(t * 2.0 - d, b + c / 2.0, c / 2.0, d);
		}

		// Token: 0x06001247 RID: 4679 RVA: 0x0000D23D File Offset: 0x0000B43D
		public static double BackEaseOut(double t, double b, double c, double d)
		{
			return c * ((t = t / d - 1.0) * t * (2.70158 * t + 1.70158) + 1.0) + b;
		}

		// Token: 0x06001248 RID: 4680 RVA: 0x0000D275 File Offset: 0x0000B475
		public static double BackEaseIn(double t, double b, double c, double d)
		{
			return c * (t /= d) * t * (2.70158 * t - 1.70158) + b;
		}

		// Token: 0x06001249 RID: 4681 RVA: 0x00070C6C File Offset: 0x0006EE6C
		public static double BackEaseInOut(double t, double b, double c, double d)
		{
			double num = 1.70158;
			if ((t /= d / 2.0) < 1.0)
			{
				return c / 2.0 * (t * t * (((num *= 1.525) + 1.0) * t - num)) + b;
			}
			return c / 2.0 * ((t -= 2.0) * t * (((num *= 1.525) + 1.0) * t + num) + 2.0) + b;
		}

		// Token: 0x0600124A RID: 4682 RVA: 0x00070D10 File Offset: 0x0006EF10
		public static double BackEaseOutIn(double t, double b, double c, double d)
		{
			if (t < d / 2.0)
			{
				return PennerDoubleAnimation.BackEaseOut(t * 2.0, b, c / 2.0, d);
			}
			return PennerDoubleAnimation.BackEaseIn(t * 2.0 - d, b + c / 2.0, c / 2.0, d);
		}

		// Token: 0x0600124B RID: 4683 RVA: 0x0000D299 File Offset: 0x0000B499
		private static void HandleEquationChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			(sender as PennerDoubleAnimation)._EasingMethod = typeof(PennerDoubleAnimation).GetMethod(e.NewValue.ToString());
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x0600124C RID: 4684 RVA: 0x0000D2C1 File Offset: 0x0000B4C1
		// (set) Token: 0x0600124D RID: 4685 RVA: 0x0000D2D3 File Offset: 0x0000B4D3
		[TypeConverter(typeof(PennerDoubleAnimationTypeConverter))]
		public PennerDoubleAnimation.Equations Equation
		{
			get
			{
				return (PennerDoubleAnimation.Equations)base.GetValue(PennerDoubleAnimation.EquationProperty);
			}
			set
			{
				base.SetValue(PennerDoubleAnimation.EquationProperty, value);
				this._EasingMethod = base.GetType().GetMethod(value.ToString());
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x0600124E RID: 4686 RVA: 0x0000D304 File Offset: 0x0000B504
		// (set) Token: 0x0600124F RID: 4687 RVA: 0x0000D316 File Offset: 0x0000B516
		public double From
		{
			get
			{
				return (double)base.GetValue(PennerDoubleAnimation.FromProperty);
			}
			set
			{
				base.SetValue(PennerDoubleAnimation.FromProperty, value);
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06001250 RID: 4688 RVA: 0x0000D329 File Offset: 0x0000B529
		// (set) Token: 0x06001251 RID: 4689 RVA: 0x0000D33B File Offset: 0x0000B53B
		public double To
		{
			get
			{
				return (double)base.GetValue(PennerDoubleAnimation.ToProperty);
			}
			set
			{
				base.SetValue(PennerDoubleAnimation.ToProperty, value);
			}
		}

		// Token: 0x04000BB5 RID: 2997
		private MethodInfo _EasingMethod;

		// Token: 0x04000BB6 RID: 2998
		public static readonly DependencyProperty EquationProperty = DependencyProperty.Register("Equation", typeof(PennerDoubleAnimation.Equations), typeof(PennerDoubleAnimation), new PropertyMetadata(PennerDoubleAnimation.Equations.Linear, new PropertyChangedCallback(PennerDoubleAnimation.HandleEquationChanged)));

		// Token: 0x04000BB7 RID: 2999
		public static readonly DependencyProperty FromProperty = DependencyProperty.Register("From", typeof(double), typeof(PennerDoubleAnimation), new PropertyMetadata(0.0));

		// Token: 0x04000BB8 RID: 3000
		public static readonly DependencyProperty ToProperty = DependencyProperty.Register("To", typeof(double), typeof(PennerDoubleAnimation), new PropertyMetadata(0.0));

		// Token: 0x020001C8 RID: 456
		public enum Equations
		{
			// Token: 0x04000BBA RID: 3002
			Linear,
			// Token: 0x04000BBB RID: 3003
			QuadEaseOut,
			// Token: 0x04000BBC RID: 3004
			QuadEaseIn,
			// Token: 0x04000BBD RID: 3005
			QuadEaseInOut,
			// Token: 0x04000BBE RID: 3006
			QuadEaseOutIn,
			// Token: 0x04000BBF RID: 3007
			ExpoEaseOut,
			// Token: 0x04000BC0 RID: 3008
			ExpoEaseIn,
			// Token: 0x04000BC1 RID: 3009
			ExpoEaseInOut,
			// Token: 0x04000BC2 RID: 3010
			ExpoEaseOutIn,
			// Token: 0x04000BC3 RID: 3011
			CubicEaseOut,
			// Token: 0x04000BC4 RID: 3012
			CubicEaseIn,
			// Token: 0x04000BC5 RID: 3013
			CubicEaseInOut,
			// Token: 0x04000BC6 RID: 3014
			CubicEaseOutIn,
			// Token: 0x04000BC7 RID: 3015
			QuartEaseOut,
			// Token: 0x04000BC8 RID: 3016
			QuartEaseIn,
			// Token: 0x04000BC9 RID: 3017
			QuartEaseInOut,
			// Token: 0x04000BCA RID: 3018
			QuartEaseOutIn,
			// Token: 0x04000BCB RID: 3019
			QuintEaseOut,
			// Token: 0x04000BCC RID: 3020
			QuintEaseIn,
			// Token: 0x04000BCD RID: 3021
			QuintEaseInOut,
			// Token: 0x04000BCE RID: 3022
			QuintEaseOutIn,
			// Token: 0x04000BCF RID: 3023
			CircEaseOut,
			// Token: 0x04000BD0 RID: 3024
			CircEaseIn,
			// Token: 0x04000BD1 RID: 3025
			CircEaseInOut,
			// Token: 0x04000BD2 RID: 3026
			CircEaseOutIn,
			// Token: 0x04000BD3 RID: 3027
			SineEaseOut,
			// Token: 0x04000BD4 RID: 3028
			SineEaseIn,
			// Token: 0x04000BD5 RID: 3029
			SineEaseInOut,
			// Token: 0x04000BD6 RID: 3030
			SineEaseOutIn,
			// Token: 0x04000BD7 RID: 3031
			ElasticEaseOut,
			// Token: 0x04000BD8 RID: 3032
			ElasticEaseIn,
			// Token: 0x04000BD9 RID: 3033
			ElasticEaseInOut,
			// Token: 0x04000BDA RID: 3034
			ElasticEaseOutIn,
			// Token: 0x04000BDB RID: 3035
			BounceEaseOut,
			// Token: 0x04000BDC RID: 3036
			BounceEaseIn,
			// Token: 0x04000BDD RID: 3037
			BounceEaseInOut,
			// Token: 0x04000BDE RID: 3038
			BounceEaseOutIn,
			// Token: 0x04000BDF RID: 3039
			BackEaseOut,
			// Token: 0x04000BE0 RID: 3040
			BackEaseIn,
			// Token: 0x04000BE1 RID: 3041
			BackEaseInOut,
			// Token: 0x04000BE2 RID: 3042
			BackEaseOutIn
		}
	}
}
