using System;
using System.Windows;
using System.Windows.Media.Animation;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x0200017A RID: 378
	public static class Animator
	{
		// Token: 0x06000F32 RID: 3890 RVA: 0x00060974 File Offset: 0x0005EB74
		public static AnimationClock AnimatePenner(DependencyObject element, DependencyProperty prop, PennerDoubleAnimation.Equations type, double to, int durationMS, EventHandler callbackFunc)
		{
			return Animator.AnimatePenner(element, prop, type, null, to, durationMS, callbackFunc);
		}

		// Token: 0x06000F33 RID: 3891 RVA: 0x00060998 File Offset: 0x0005EB98
		public static AnimationClock AnimatePenner(DependencyObject element, DependencyProperty prop, PennerDoubleAnimation.Equations type, double? from, double to, int durationMS, EventHandler callbackFunc)
		{
			double num = (double.IsNaN((double)((element != null) ? element.GetValue(prop) : null)) ? 0.0 : ((double)element.GetValue(prop)));
			PennerDoubleAnimation pennerDoubleAnimation = new PennerDoubleAnimation(type, from.GetValueOrDefault(num), to);
			return Animator.Animate(element, prop, pennerDoubleAnimation, durationMS, null, null, callbackFunc);
		}

		// Token: 0x06000F34 RID: 3892 RVA: 0x00060A08 File Offset: 0x0005EC08
		public static AnimationClock AnimateDouble(DependencyObject element, DependencyProperty prop, double? from, double to, int durationMS, double? accel, double? decel, EventHandler callbackFunc)
		{
			double num = (double.IsNaN((double)((element != null) ? element.GetValue(prop) : null)) ? 0.0 : ((double)element.GetValue(prop)));
			DoubleAnimation doubleAnimation = new DoubleAnimation
			{
				From = new double?(from.GetValueOrDefault(num)),
				To = new double?(to)
			};
			return Animator.Animate(element, prop, doubleAnimation, durationMS, accel, decel, callbackFunc);
		}

		// Token: 0x06000F35 RID: 3893 RVA: 0x0000B2C7 File Offset: 0x000094C7
		public static void ClearAnimation(DependencyObject animatable, DependencyProperty property)
		{
			if (animatable != null)
			{
				animatable.SetValue(property, animatable.GetValue(property));
				((IAnimatable)animatable).ApplyAnimationClock(property, null);
			}
		}

		// Token: 0x06000F36 RID: 3894 RVA: 0x00060A7C File Offset: 0x0005EC7C
		private static AnimationClock Animate(DependencyObject animatable, DependencyProperty prop, AnimationTimeline anim, int duration, double? accel, double? decel, EventHandler func)
		{
			anim.AccelerationRatio = accel.GetValueOrDefault(0.0);
			anim.DecelerationRatio = decel.GetValueOrDefault(0.0);
			anim.Duration = TimeSpan.FromMilliseconds((double)duration);
			anim.Freeze();
			AnimationClock animClock = anim.CreateClock();
			animClock.Completed += delegate(object sender, EventArgs e)
			{
				Animator.ClearAnimation(animatable, prop);
			};
			if (func != null)
			{
				animClock.Completed += func;
			}
			animClock.Controller.Begin();
			Animator.ClearAnimation(animatable, prop);
			((IAnimatable)animatable).ApplyAnimationClock(prop, animClock);
			return animClock;
		}
	}
}
