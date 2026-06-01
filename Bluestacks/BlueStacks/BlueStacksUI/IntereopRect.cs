using System;
using System.Drawing;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace BlueStacks.BlueStacksUI
{
	// Token: 0x02000279 RID: 633
	[Serializable]
	public struct IntereopRect : IEquatable<IntereopRect>
	{
		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06001705 RID: 5893 RVA: 0x0000F835 File Offset: 0x0000DA35
		// (set) Token: 0x06001706 RID: 5894 RVA: 0x0000F83D File Offset: 0x0000DA3D
		public int Left
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this._left;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this._left = value;
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06001707 RID: 5895 RVA: 0x0000F846 File Offset: 0x0000DA46
		// (set) Token: 0x06001708 RID: 5896 RVA: 0x0000F84E File Offset: 0x0000DA4E
		public int Top
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this._top;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this._top = value;
			}
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06001709 RID: 5897 RVA: 0x0000F857 File Offset: 0x0000DA57
		// (set) Token: 0x0600170A RID: 5898 RVA: 0x0000F85F File Offset: 0x0000DA5F
		public int Right
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this._right;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this._right = value;
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x0600170B RID: 5899 RVA: 0x0000F868 File Offset: 0x0000DA68
		// (set) Token: 0x0600170C RID: 5900 RVA: 0x0000F870 File Offset: 0x0000DA70
		public int Bottom
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this._bottom;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this._bottom = value;
			}
		}

		// Token: 0x0600170D RID: 5901 RVA: 0x0000F879 File Offset: 0x0000DA79
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public IntereopRect(int left, int top, int right, int bottom)
		{
			this._left = left;
			this._top = top;
			this._right = right;
			this._bottom = bottom;
		}

		// Token: 0x0600170E RID: 5902 RVA: 0x0000F898 File Offset: 0x0000DA98
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public IntereopRect(Rectangle r)
		{
			this._left = r.Left;
			this._top = r.Top;
			this._right = r.Right;
			this._bottom = r.Bottom;
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x0600170F RID: 5903 RVA: 0x0000F835 File Offset: 0x0000DA35
		// (set) Token: 0x06001710 RID: 5904 RVA: 0x0000F8CE File Offset: 0x0000DACE
		public int X
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this._left;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this._right -= this._left - value;
				this._left = value;
			}
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06001711 RID: 5905 RVA: 0x0000F846 File Offset: 0x0000DA46
		// (set) Token: 0x06001712 RID: 5906 RVA: 0x0000F8EC File Offset: 0x0000DAEC
		public int Y
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this._top;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this._bottom -= this._top - value;
				this._top = value;
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06001713 RID: 5907 RVA: 0x0000F90A File Offset: 0x0000DB0A
		// (set) Token: 0x06001714 RID: 5908 RVA: 0x0000F919 File Offset: 0x0000DB19
		public int Height
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this._bottom - this._top;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this._bottom = value + this._top;
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06001715 RID: 5909 RVA: 0x0000F929 File Offset: 0x0000DB29
		// (set) Token: 0x06001716 RID: 5910 RVA: 0x0000F938 File Offset: 0x0000DB38
		public int Width
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this._right - this._left;
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this._right = value + this._left;
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06001717 RID: 5911 RVA: 0x0000F948 File Offset: 0x0000DB48
		// (set) Token: 0x06001718 RID: 5912 RVA: 0x0000F95B File Offset: 0x0000DB5B
		public Point Location
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return new Point(this._left, this._top);
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this.X = value.X;
				this.Y = value.Y;
			}
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06001719 RID: 5913 RVA: 0x0000F977 File Offset: 0x0000DB77
		// (set) Token: 0x0600171A RID: 5914 RVA: 0x0000F98A File Offset: 0x0000DB8A
		public Size Size
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return new Size(this.Width, this.Height);
			}
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				this.Width = value.Width;
				this.Height = value.Height;
			}
		}

		// Token: 0x0600171B RID: 5915 RVA: 0x0000F9A6 File Offset: 0x0000DBA6
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static implicit operator Rectangle(IntereopRect r)
		{
			return new Rectangle(r.Left, r.Top, r.Width, r.Height);
		}

		// Token: 0x0600171C RID: 5916 RVA: 0x0000F9C9 File Offset: 0x0000DBC9
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static implicit operator IntereopRect(Rectangle r)
		{
			return new IntereopRect(r);
		}

		// Token: 0x0600171D RID: 5917 RVA: 0x0000F9D1 File Offset: 0x0000DBD1
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool operator ==(IntereopRect r1, IntereopRect r2)
		{
			return r1._left == r2._left && r1._top == r2._top && r1._right == r2._right && r1._bottom == r2._bottom;
		}

		// Token: 0x0600171E RID: 5918 RVA: 0x0000FA0D File Offset: 0x0000DC0D
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static bool operator !=(IntereopRect r1, IntereopRect r2)
		{
			return !(r1 == r2);
		}

		// Token: 0x0600171F RID: 5919 RVA: 0x0000FA19 File Offset: 0x0000DC19
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public bool Equals(IntereopRect r)
		{
			return r._left == this._left && r._top == this._top && r._right == this._right && r._bottom == this._bottom;
		}

		// Token: 0x06001720 RID: 5920 RVA: 0x00089894 File Offset: 0x00087A94
		public override bool Equals(object obj)
		{
			if (obj is IntereopRect)
			{
				IntereopRect intereopRect = (IntereopRect)obj;
				return this.Equals(intereopRect);
			}
			return false;
		}

		// Token: 0x06001721 RID: 5921 RVA: 0x0000FA55 File Offset: 0x0000DC55
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public override int GetHashCode()
		{
			return this._left ^ this._top ^ this._right ^ this._bottom;
		}

		// Token: 0x06001722 RID: 5922 RVA: 0x000898BC File Offset: 0x00087ABC
		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, "{{Left={0},Top={1},Right={2},Bottom={3}}}", new object[] { this._left, this._top, this._right, this._bottom });
		}

		// Token: 0x06001723 RID: 5923 RVA: 0x0000FA72 File Offset: 0x0000DC72
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Rectangle ToRectangle()
		{
			return new Rectangle(this._left, this._top, this.Width, this.Height);
		}

		// Token: 0x06001724 RID: 5924 RVA: 0x0000FA91 File Offset: 0x0000DC91
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public IntereopRect ToIntereopRect()
		{
			return this;
		}

		// Token: 0x04000E42 RID: 3650
		private int _left;

		// Token: 0x04000E43 RID: 3651
		private int _top;

		// Token: 0x04000E44 RID: 3652
		private int _right;

		// Token: 0x04000E45 RID: 3653
		private int _bottom;
	}
}
